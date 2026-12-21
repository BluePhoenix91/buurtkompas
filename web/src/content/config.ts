import { defineCollection, z } from "astro:content";
import { glob } from "astro/loaders";
import { isIconName } from "../lib/icons";

// Lucide icon name. An unknown name fails the build.
const iconSchema = z.string().refine(isIconName, (name) => ({
  message: `Unknown Lucide icon "${name}"`,
}));

// Shared schemas for nested objects
const coordinatesSchema = z.object({
  lat: z.number(),
  lon: z.number(),
});

const coordinatesWithZoomSchema = coordinatesSchema.extend({
  zoom: z.number(),
});

const labelSchema = z.object({
  text: z.string(),
  icon: iconSchema,
});

const valueCardSchema = z.object({
  icon: iconSchema,
  title: z.string(),
  distance: z.string(),
  distanceIcon: iconSchema.or(z.literal("")).optional(), // Empty for cards without a distance
  description: z.string(),
  detail: z.string(),
});

const featureSchema = z.object({
  text: z.string(),
  icon: iconSchema,
});

const dogParkSchema = z.object({
  icon: iconSchema,
  name: z.string(),
  distance: z.string(),
  distanceIcon: iconSchema.optional(),
  coordinates: coordinatesSchema,
  features: z.array(featureSchema),
});

const vetSchema = z.object({
  icon: iconSchema,
  name: z.string(),
  street: z.string(),
  streetNumber: z.string(),
  bus: z.string().optional(),
  municipality: z.string(), // Required - fix at data source if null
  postalCode: z.string(), // Required - fix at data source if null
  distance: z.string(),
  distanceIcon: iconSchema.optional(),
  coordinates: coordinatesSchema,
});

const petStoreSchema = z.object({
  icon: iconSchema,
  name: z.string(),
  street: z.string(),
  streetNumber: z.string(),
  bus: z.string().optional(),
  municipality: z.string(), // Required - fix at data source if null
  postalCode: z.string(), // Required - fix at data source if null
  distance: z.string(),
  distanceIcon: iconSchema.optional(),
  coordinates: coordinatesSchema,
});

// Main neighborhood schema
const neighborhoodSchema = z.object({
  id: z.string(),
  city: z.string(),
  name: z.string(),
  subtitle: z.string(),
  dateAdded: z.string(),
  postalCode: z.string().nullable(), // Can be null - fix at data source
  inhabitants: z.number(),
  labels: z.array(labelSchema),
  intro: z.string(),
  coordinates: coordinatesWithZoomSchema,
  valueCards: z.array(valueCardSchema),
  facilities: z.object({
    intro: z.string(),
  }),
  dogParks: z.object({
    intro: z.string(),
    parks: z.array(dogParkSchema),
  }),
  vets: z.object({
    intro: z.string(),
    practices: z.array(vetSchema),
  }),
  petStores: z.object({
    intro: z.string(),
    stores: z.array(petStoreSchema),
  }),
  dailyLife: z.object({
    title: z.string(),
    intro: z.string(),
    benefits: z.array(z.string()),
  }),
  contributionCTA: z.object({
    heading: z.string(),
    intro: z.string(),
    typeformId: z.string(),
  }),
  statistics: z.object({
    intro: z.string(),
    medianPrice: z.number(),
    inhabitants: z.number(),
    availableHomes: z.number().nullable(), // May not be available for all areas
    pricePerSqm: z.number().nullable(), // May not be available for all areas
  }),
  houses: z.object({
    intro: z.string(),
    hasOwnPostalCode: z.boolean(),
  }),
  neighboringNeighborhoods: z.array(z.string()).optional(),
});

// Define the neighborhoods collection
const neighborhoods = defineCollection({
  loader: glob({ pattern: "**/*.json", base: "./src/content/neighborhoods" }),
  schema: neighborhoodSchema,
});

export const collections = {
  neighborhoods,
};

// Export the schema type for use in components
export type NeighborhoodData = z.infer<typeof neighborhoodSchema>;
