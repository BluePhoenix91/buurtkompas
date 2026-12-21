# Query Examples for Researcher Agent

This document contains tested SQL query patterns for extracting neighborhood data.
All queries use `mcp__buurtkompas_dev__query`. All tables are in the `gis` schema.
Replace `{neighborhood_id}` with the slug, e.g. `gent-dampoort`.

---

## Common Query Patterns

### 1. Get Neighborhood Basic Info
```sql
SELECT
  id,
  name,
  city,
  province,
  area_km2,
  ST_Y(centroid) AS center_lat,
  ST_X(centroid) AS center_lon,
  ST_YMax(boundary) AS bbox_north,
  ST_YMin(boundary) AS bbox_south,
  ST_XMax(boundary) AS bbox_east,
  ST_XMin(boundary) AS bbox_west
FROM gis.neighborhoods
WHERE id = '{neighborhood_id}';
```

### 2. Get POIs with Address Details
Nearest first, within a radius around the centroid. NULL means OpenStreetMap has no value: keep it `null`.
```sql
SELECT
  p.name,
  p.street,
  p.house_number,
  p.postal_code,
  COALESCE(p.city, loc.city) AS municipality,
  ST_Y(p.location) AS lat,
  ST_X(p.location) AS lon,
  ROUND(ST_DistanceSphere(p.location, n.centroid)) AS distance_meters,
  ROUND(ST_DistanceSphere(p.location, n.centroid) / 80) AS walking_time_minutes
FROM gis.pois p
JOIN gis.neighborhoods n ON n.id = '{neighborhood_id}'
LEFT JOIN gis.neighborhoods loc ON ST_Covers(loc.boundary, p.location)
WHERE p.category = 'vet'
AND ST_DWithin(p.location::geography, n.centroid::geography, 3000)  -- radius in meters
ORDER BY distance_meters
LIMIT 10;
```

### 3. Get POI Counts for All Categories
```sql
SELECT c.category, c.poi_count, ROUND(c.nearest_distance_m) AS nearest_distance_m
FROM gis.mv_neighborhood_poi_counts c
JOIN gis.neighborhoods n ON n.nis_code = c.nis_code
WHERE n.id = '{neighborhood_id}'
ORDER BY c.category;
```

### 4. Get Neighboring Neighborhoods
```sql
SELECT
  n2.id,
  n2.name,
  ST_Distance(n1.centroid::geography, n2.centroid::geography) AS distance_meters
FROM gis.neighborhoods n1
CROSS JOIN gis.neighborhoods n2
WHERE n1.id = '{neighborhood_id}'
AND n2.id != n1.id
AND n1.city = n2.city
ORDER BY distance_meters
LIMIT 5;
```

### 5. Get Statistics for Neighborhood
Population and house prices have different years. The price is for the whole municipality.
```sql
SELECT
  pop.population AS inhabitants,
  pop.population_density,
  pop.year AS population_year,
  price.median_house_price,
  price.year AS house_price_year
FROM gis.neighborhoods n
LEFT JOIN LATERAL (
  SELECT population, population_density, year
  FROM gis.neighborhood_statistics
  WHERE neighborhood_id = n.id AND population IS NOT NULL
  ORDER BY year DESC LIMIT 1
) pop ON true
LEFT JOIN LATERAL (
  SELECT median_house_price, year
  FROM gis.neighborhood_statistics
  WHERE neighborhood_id = n.id AND median_house_price IS NOT NULL
  ORDER BY year DESC LIMIT 1
) price ON true
WHERE n.id = '{neighborhood_id}';
```

### 6. Count Neighborhoods in City
```sql
SELECT COUNT(*) AS total_neighborhoods
FROM gis.neighborhoods
WHERE city = 'Gent';
```

### 7. Get Postal Code
A neighborhood can have several postal codes. `is_main` marks the one that covers the largest area.
```sql
SELECT postal_code, area_share
FROM gis.neighborhood_postal_codes
WHERE neighborhood_id = '{neighborhood_id}'
AND is_main;
```

---

## Adaptive Radius Strategy

When querying for POIs, use neighborhood size to determine search radius:

```sql
-- Calculate base radius from neighborhood area
SELECT
  CASE
    WHEN area_km2 < 1 THEN 1000    -- Small urban: 1km
    WHEN area_km2 < 3 THEN 1500    -- Medium: 1.5km
    WHEN area_km2 < 5 THEN 2000    -- Large: 2km
    ELSE 3000                       -- Very large/rural: 3km
  END AS base_radius_m
FROM gis.neighborhoods
WHERE id = '{neighborhood_id}';
```

### Category-Specific Radius Multipliers
- `vet`: 1.5x base (vets are less common, willing to travel further)
- `pet_store`: 1.0x base
- `dog_park`: 1.2x base (important, worth slightly longer walk)
- `park`: 0.8x base (usually many nearby)
- `supermarket`: 1.0x base
- `pharmacy`: 1.0x base
- `school`: 1.0x base
- `bus_stop`: 0.5x base (should be very close)
- `train_station`: 2.0x base (regional connectivity, expect further)

---

## Dog Park Feature Inference

Dog parks in OSM have sparse tagging (~27% have fence info, ~11% have surface info).
Use this query to extract features with tag-based AND name-based inference:

```sql
-- Extract dog park features with tag + name inference
SELECT
  p.osm_id,
  p.name,  -- NULL when OpenStreetMap has no name: keep it null
  ST_Y(p.location) AS lat,
  ST_X(p.location) AS lon,
  ROUND(ST_Distance(p.location::geography, n.centroid::geography)) AS distance_meters,

  -- Fenced: tags first, then name inference
  CASE
    WHEN p.osm_tags->>'barrier' IN ('fence', 'hedge') THEN true
    WHEN p.osm_tags->>'fenced' = 'yes' THEN true
    WHEN p.osm_tags->>'fence' = 'yes' THEN true
    WHEN p.osm_tags->>'fence_type' IS NOT NULL THEN true
    WHEN LOWER(p.name) LIKE '%losloop%' THEN true
    WHEN LOWER(p.name) LIKE '%hondenweide%' THEN true
    WHEN LOWER(p.name) LIKE '%hondenspeelweide%' THEN true
    WHEN LOWER(p.name) LIKE '%hondenspeelzone%' THEN true
    WHEN LOWER(p.name) LIKE '%hondenpark%' THEN true
    WHEN LOWER(p.name) LIKE '%hondenzone%' THEN true
    WHEN LOWER(p.name) LIKE '%vrijheidszone%' THEN true
    ELSE false
  END AS is_fenced,

  -- Surface: tags first, then name inference
  COALESCE(
    p.osm_tags->>'surface',
    CASE p.osm_tags->>'landuse'
      WHEN 'grass' THEN 'grass'
      WHEN 'meadow' THEN 'grass'
      WHEN 'forest' THEN 'mixed'
    END,
    CASE p.osm_tags->>'landcover' WHEN 'grass' THEN 'grass' END,
    CASE p.osm_tags->>'natural' WHEN 'sand' THEN 'sand' END,
    CASE
      WHEN LOWER(p.name) LIKE '%weide%' THEN 'grass'
      WHEN LOWER(p.name) LIKE '%bos%' THEN 'mixed'
    END
  ) AS surface,

  -- Water: tags first, then name/description
  CASE
    WHEN p.osm_tags->>'swimming:dog' = 'yes' THEN true
    WHEN LOWER(COALESCE(p.name, '')) LIKE '%water%' THEN true
    WHEN LOWER(COALESCE(p.name, '')) LIKE '%zwem%' THEN true
    WHEN LOWER(COALESCE(p.osm_tags->>'description', '')) LIKE '%water%' THEN true
    WHEN LOWER(COALESCE(p.osm_tags->>'description', '')) LIKE '%zwem%' THEN true
    ELSE false
  END AS has_water,

  -- Additional optional features (sparse coverage, include when available)
  p.osm_tags->>'wheelchair' AS is_accessible,  -- 19% coverage: 'yes', 'no', 'limited'
  CASE p.osm_tags->>'lit'
    WHEN 'yes' THEN true
    WHEN 'no' THEN false
  END AS is_lit,  -- 2% coverage
  p.osm_tags->>'opening_hours' AS opening_hours,  -- 3% coverage
  CASE WHEN p.osm_tags->>'small_dog' IS NOT NULL THEN true END AS has_small_dog_area  -- 2% coverage

FROM gis.pois p
CROSS JOIN (SELECT centroid FROM gis.neighborhoods WHERE id = '{neighborhood_id}') n
WHERE p.category = 'dog_park'
AND ST_DWithin(p.location::geography, n.centroid::geography, 3000)
ORDER BY distance_meters
LIMIT 10;
```

### Name Pattern Inference Rules

Belgian dog park names follow predictable patterns:

| Name Pattern | Implies | Example |
|--------------|---------|---------|
| `*losloop*` | Fenced (official off-leash zone) | Hondenlosloopzone |
| `*hondenweide*` | Fenced, grass surface | Hondenweide Muizen |
| `*hondenspeelweide*` | Fenced, grass surface | Hondenspeelweide |
| `*hondenpark*` | Fenced | Hondenpark |
| `*hondenzone*` | Fenced | Hondenzone |
| `*vrijheidszone*` | Fenced | Zone de liberté |
| `*weide*` | Grass surface | Any *weide |
| `*bos*` | Mixed/forest surface | Hondenlosloopbos |
| `*water*`, `*zwem*` | Has water | Hondenzwemzone |

---

## Walking Time Estimation

Convert distance to walking time using:
```
walking_minutes = ROUND(distance_meters / 80)
```

This assumes 5 km/h walking speed (80 meters per minute).
Mark times as "estimated" in output.
