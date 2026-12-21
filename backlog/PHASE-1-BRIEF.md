# Phase 1 brief: repair the 91 pages

**Written:** 21 December 2026, as a handoff from the planning chat to Claude Code.
**Owner:** Jason. He works alone, runs the dev server and pushes himself. Leave changes uncommitted unless he says otherwise.
**Full plan:** Claude Doc "Buurtkompas: plan to rank in Google" (not in this repo). This file carries everything from it that the build needs.

## Why this work exists

Search Console, 28 days to 16 December 2026: 34 clicks, about 7,000 impressions, average position 11. Two thirds of impressions sit at positions 7 to 12. The pages are almost on page one and get almost no clicks.

The plan: add no new neighbourhood pages for now. Repair the 91 that exist, then build one comparison page for Gent. On 30 April 2027 one number decides what happens next: clicks in 28 days. 100 or more means expand to Antwerpen; under 50 means stop the SEO work.

Phase 1 is the repair. Target date for the first release: 15 January 2027.

## State of the machine (21 December 2026)

- The local database was lost in a PC reset. Nothing in `buurtkompas_dev` exists any more.
- The Lightsail server database `buurtkompas` is empty (PostGIS only). It was never loaded. Do not look there for data.
- The live site does not depend on a database: Amplify builds from the JSON files in `web/src/content/neighborhoods/` on push to `main`. There is no `.github` folder; the content workflow in Epic Q was never built.
- This repo equals GitHub (last commit 22 July 2026). Live deploy dates from 17 June 2026.
- Docker is installed on the PC. PostgreSQL is not.
- Raw data that survived: `D:\data\statbel\OPENDATA_SECTOREN_2024.txt` (population). The house price file and the OSM extract are gone.

## Task 0: get a database back, in Docker

1. Add a `docker-compose.yml` at the repo root with a PostGIS container, database `buurtkompas_dev`, port 5432, a named volume. Match PostgreSQL 18 and PostGIS 3.5 or newer if an image exists, otherwise the newest PostGIS image available.
2. Apply the EF Core migrations (`pipeline/src/Pipeline.Core/Migrations`). Project rule: schema changes go through EF Core, never the legacy SQL in `database/`.
3. Check whether the EF migrations create the `gis` schema at all. Only content migrations are visible (`CreateContentSchema`, `SeedValueCardTemplates`); the `gis` tables may have been created by the staging repositories or by the legacy scripts. Find out and report before working around it.
4. Run the imports: `ImportBoundariesCommand`, `ImportStatbelCommand`, `ImportOsmCommand`, then `RefreshViewsCommand`. Expected size from the project notes: about 2,800 neighbourhoods and about 63,000 POIs.
5. Fix the house price import first, see the bug below.
6. Write the whole rebuild as one script so it can be repeated.

Known bugs in `backlog/Bugs/`:
- `2026-02-07-statbel-house-prices-url-broken.md`: Statbel moved the price file, the import gets a 404 and `median_house_price` stays NULL. The new URLs are in that file. Statbel blocks some automated downloads; if the download fails, ask Jason to fetch the file by hand.
- `2026-01-06-poi-address-fields-not-extracted.md`: likely source of the "Unnamed" values on live pages. Confirm.

## Task 1: the data fix, on all 91 pages

Findings from a check of the 91 page JSONs:

| Problem | Count |
|---|---|
| `pricePerSqm` or `availableHomes` is null | 82 pages |
| `medianPrice` is exactly 353000 | 67 pages (45 Gent, all 22 Antwerpen) |
| `medianPrice` is 0 | 7 pages (Melle 4, Wachtebeke 3) |
| contains the string "Unnamed" | 35 pages, mostly vet and pet-store street and house-number fields |

**Where 353,000 comes from.** It is hard-coded as the example value in `agents/writer/prompt-v1.md` (line 181), `agents/writer/references/output-example.json` and `agents/researcher/references/output-example.json`. Gent and Antwerpen cannot share a municipal median to the euro, so at least the Antwerpen value was copied from the example and not read from data. Nine Gent pages carry other round figures (275000, 285000, 425000 and so on) with no sector price source in the pipeline; treat those as invented until checked. Whether 353,000 is right for Gent is open: check it against the Statbel file once loaded.

What to do:
1. **Stop the agents inventing numbers.** A statistic may only appear in output when the researcher's query returned it. Replace the example values in the prompt and example files with obviously fake placeholders or nulls, and add a check in the pipeline that compares every numeric statistic in the writer's output with the researcher's input.
2. Replace every price with the value from the database, or null.
3. Where Statbel publishes no figure (it only publishes a sector price from 16 sales a year), the page says "te weinig verkopen om te publiceren". No €0, no empty tile.
4. Remove "Unnamed" and other null leftovers from rendered output.
5. **Add a data check that fails the build**: no price of 0, no "Unnamed", no null rendered as text, no number that is identical across two municipalities.
6. Map each page's sector to the Statbel 2025 sector codes, and to its wijk and deelgemeente. Check postcode and inhabitants per page. Known case: Achtendries shows postcode 9040, a council file says 9041.

## Task 2: the new page, on the test half only

Half of the 91 pages get the new page, half keep the old one, so the effect can be measured. The two halves are matched on impressions. The split is fixed: `backlog/phase-1-test-split.json` (46 test, 45 control), with the numbers behind it in `backlog/PHASE-1-TEST-SPLIT.md`. Drive the new page from that list. Do not move pages between halves.

**Design source:** `designs/antwoord-eerst/` in this repo, copied from the design canvas. It is a React prototype; the build target is Astro, server-rendered. Start from `wonen-in-wondelgem.html` and `verdict/`. Tokens are in `tokens/`.

`verdict/HANDOFF.md` came with the design and is partly out of date. Where it and this brief disagree, this brief wins:

| Topic | HANDOFF.md says | Do this instead |
|---|---|---|
| Title and H1 | "Wonen in Wondelgem met een hond" | "{Name}, {deelgemeente} ({postcode} {city})", no "met een hond". The first sentence says where the place is. |
| Score weights | losloop 25, groen 20, zorg 15, prijs 15, OV 15, winkels 10 | losloop 30, groen 25, zorg 15, OV 15, winkels 15. Price is out of the score and shown beside it. |
| Footer | mentions "geen consumentenreview" | Removed. Footer is "Buurtgidsen voor hondenbaasjes in Gent." and "© 2026 Buurtkompas · Gent". |
| Huizen and bewoners | probably separate URLs | Tabs on the same URL. Existing `/huizen/` URLs must keep working; no URL may disappear. |

Still valid from HANDOFF.md, keep them: all claim content is in the initial HTML, collapsing is visual only; claim headings name entity, place and judgement; one H1, claims are H2; the verdict sentence stands alone as an answer; no `aggregateRating` markup for the pootscore.

**What stays of the dog angle.** The pootscore, the verdict sentence, "past bij jou als / minder als", the scored claims and the brand voice all stay. The dog angle leaves the title and H1 only. It is the lens, not the front door.

**Rules for the score**
- A claim renders with a score only when the database holds its data. Otherwise it shows "nog geen data" and stays out of the score.
- When a claim has no data, the remaining weights scale up proportionally.
- Horeca is unscored for now.
- Where a statistical sector is too small to score sensibly, score at wijk level and say so on the page.
- No Google review stars or ratings anywhere: there is no licence for them.

**Copy rules.** Jason called the design "too defensive and too literal". These are his rules:
- State the finding and its source. Nothing more.
- Never claim streets were walked or addresses checked in person.
- No disclaimers about what the score is not.
- No apology for missing data, and no copy that explains its own method.
- The three-pass claim structure (heading, score note, prose) is fine and stays.
- No em-dashes in any copy.

**Also on the new page**
- A streets block: the streets in the sector. A quarter of search impressions are street names.
- Schema type `Place`. The current `"@type": "Neighborhood"` in `web/src/components/NeighborhoodSchema.astro` does not exist in schema.org.
- Breadcrumbs: city, deelgemeente or wijk, page.
- Keep OpenStreetMap attribution (ODbL).

**Small fixes found on the live site**
- `robots.txt` points at the non-www sitemap; the site lives on www.
- `/huizen/` pages have no noindex and repeat the main page's H1; 19 of them sit in "crawled, currently not indexed".
- Pages carry only 4 to 8 internal links.

## Not in phase 1

- New neighbourhood pages.
- The comparison page "Wijken van Gent vergeleken". That is phase 2, due 19 February 2027.
- A dog-park finder. Checked on 21 December: three dedicated sites and every municipality already hold those searches.
- Changes to the Lightsail server.

## How the test is read

Release by 15 January. On 15 February, compare average position over the four weeks from 16 January, each half against its own four weeks before. New design ahead by one position or more: roll out to all pages. Within one position: roll out anyway. Behind by one or more: keep the old page.

So the release must not change anything on the control half except the Task 1 data fix.
