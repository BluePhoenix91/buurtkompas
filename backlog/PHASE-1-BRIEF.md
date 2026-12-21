# Phase 1 brief: repair the 91 pages

**Written:** 21 December 2026, as a handoff from the planning chat to Claude Code.
**Updated:** 21 December 2026, after Task 0 was finished. Task 1 is next.
**Owner:** Jason. He works alone, runs the dev server and pushes himself. Leave changes uncommitted unless he says otherwise.
**Full plan:** Claude Doc "Buurtkompas: plan to rank in Google" (not in this repo). This file carries everything from it that the build needs.

## Why this work exists

Search Console, 28 days to 16 December 2026: 34 clicks, about 7,000 impressions, average position 11. Two thirds of impressions sit at positions 7 to 12. The pages are almost on page one and get almost no clicks.

The plan: add no new neighbourhood pages for now. Repair the 91 that exist, then build one comparison page for Gent. On 30 April 2027 one number decides what happens next: clicks in 28 days. 100 or more means expand to Antwerpen; under 50 means stop the SEO work.

Phase 1 is the repair. Target date for the first release: 15 January 2027.

## Working rules

- Do not commit or push unless Jason asks for it.
- Never put a number on a page that the database doesn't hold.
- If a Statbel download fails, tell Jason which file to fetch by hand. Don't work around it.
- Ask before generating an EF migration, and again before applying it to `buurtkompas_dev`. Test it on a throwaway copy first: `createdb -T buurtkompas_dev <name>`.
- The repo is public. No keys or passwords in it.

## State of the machine

- `buurtkompas_dev` runs in Docker and is complete. `docker compose up -d --wait` starts it, `docker compose run --rm rebuild` builds it up from nothing. Steps and years are in `pipeline/rebuild-database.sh`.
- .NET code only runs in the container (`docker compose run --rm dotnet`). Smart App Control on Windows blocks our own DLLs.
- The Lightsail server database `buurtkompas` is empty and nothing deploys to it. Do not look there for data.
- The live site does not depend on a database: Amplify builds from the JSON files in `web/src/content/neighborhoods/` on push to `main`.
- The site stood still from 17 June to 21 December 2026, although web changes were pushed in July. Most likely cause: Font Awesome rejected the key that `npm ci` needed. Font Awesome is now replaced by Lucide, which needs no key. The first deploy that works also puts July's changes live (feedback form hidden, map pop-ups changed), on both halves of the test.
- `.mcp.json` was lost in a PC reset, so the content agents have no database connection. Queries from a session work through `docker exec -i buurtkompas-db psql -U postgres -d buurtkompas_dev`.

## Task 0: get a database back, in Docker (done)

| In the database | Rows | Source |
|---|---|---|
| `gis.neighborhoods` / `gis.statistical_sectors` | 2,800 / 9,919 | Statbel sectors of 2024 |
| `gis.pois` | 64,093 | OpenStreetMap, 21 December 2026 |
| `gis.neighborhood_statistics`, year 2024 | 2,800 | Statbel population |
| `gis.neighborhood_statistics`, year 2025 | 2,794 | Statbel house prices |
| `gis.sector_postal_codes`, view `gis.neighborhood_postal_codes` | all neighbourhoods | list in the repo, agrees with OSM's own postcodes in 99.1% of 3,214 cases |
| `gis.poi_address_fixes` | 389 | address fixes from January 2026, 50 by hand and 339 automatic |

## Decisions

| Topic | Decision | Why |
|---|---|---|
| House price | Median of all houses, 2025, per municipality | Newest full year, and what a reader expects "median house price" to mean |
| Price file | Statbel's yearly file, not the quarterly one | A yearly median cannot be derived from quarterly medians |
| Population | 2024 | Has to match the sector boundaries, which are from 2024 |
| Figures of different years | Take each figure from the latest year that has it | Population is in the 2024 rows, prices in the 2025 rows |
| Merged municipalities | Show the price of the merged municipality and say so on the page | Statbel only publishes that one |
| Postcode of a neighbourhood | The one that covers most of its area (`is_main`) | The old query picked one without looking at area |
| Addresses | OpenStreetMap first, then the address fixes. Unknown stays null | Never "Unnamed", 0 or a guess |
| `gis` schema | Owned by EF migrations. Imports only fill the tables | Dropping a table takes the views with it |
| Icons | Lucide, by name, through `web/src/components/Icon.astro` | Free, no key. An unknown name in the page data fails the build |

## Task 1: the data fix, on all 91 pages

Findings from a check of the 91 page JSONs:

| Problem | Count |
|---|---|
| `pricePerSqm` or `availableHomes` is null | 82 pages |
| `medianPrice` is exactly 353000 | 67 pages (45 Gent, all 22 Antwerpen) |
| `medianPrice` is 0 | 7 pages (Melle 4, Wachtebeke 3) |
| contains the string "Unnamed" | 35 pages, mostly vet and pet-store street and house-number fields |

**353,000 is wrong everywhere.** Statbel's file has it for neither Gent nor Antwerpen, in any year since 2010 or for any house type. It is still hard-coded as the example value in `agents/writer/prompt-v1.md` (line 181), `agents/writer/references/output-example.json` and `agents/researcher/references/output-example.json`. None of the 91 pages shows the right price:

| Municipality | On the pages | Statbel 2025 |
|---|---|---|
| Gent | 353,000 on 45 pages, 8 other figures on 9 pages | 386,100 |
| Antwerpen | 353,000 | 369,000 |
| Aalst | 265,000 | 305,000 |
| Aalter | 276,250 | 367,000 |
| Edegem | 430,000 | 515,000 |
| Drogenbos | 360,500 | 419,500 |
| Melle | 0 | 412,589 (Merelbeke-Melle) |
| Wachtebeke | 0 | 419,000 (Lochristi) |

**Prices and postcodes are also in the running text.** 82 pages mention a price in a sentence (mostly `intro` and `statistics.intro`), 84 mention a postcode. Changing only the number fields leaves pages that contradict themselves. Dampoort for example says that 353,000 is "onder het Gentse gemiddelde", which can't be said at all with one price per municipality.

**Where "Unnamed" comes from.** OSM has no street for many vets and pet stores, the output format did not allow an empty field, and an example query filled in "Unnamed". With the address fixes, 21 of the 719 vets and pet stores in Flanders and Brussels still have no street. The automatic fixes are the nearest address and can be the neighbour's: check the ones that end up on a page.

**Wrong postcodes on the pages**, compared with `is_main`:

| Page | Shows | Should be |
|---|---|---|
| `aalter-bellem-centrum` | 9880 | 9881 |
| `antwerpen-astrid-bad-oostwijk` | 2000 | 2018 |
| `antwerpen-atheneum-stationswijk` | 2000 | 2018 (58% of the area) |
| `antwerpen-blokken-kruishofstr-wilrpl` | 2018 | 2020 (60%) |
| `edegem-boerenleger` | 2610 | 2650 |
| `gent-belle-vue` | 9000 | 9050 |
| `gent-bugten` | 9000 | 9051 |
| `gent-drie-zwaantjes` | 9000 | 9041 |
| `gent-groot-begijnhof` | 9000 | 9040 |
| `gent-konleopoldstraat` | 9000 | 9052 |
| `gent-mendonk` | 9000 | 9042 |

`gent-jfkennedylaan` is an exact tie between 9000 and 9042 and stays at 9000. `gent-achtendries` covers both 9040 (55%) and 9041 (45%), which explains the council file.

**Which page belongs to which neighbourhood.** 76 of the 91 page slugs are also the `id` in `gis.neighborhoods`, and their inhabitants are all correct. The other 15:

| Page | In the database |
|---|---|
| `antwerpen-antwerpen-kern-oude-stad-spaanse-wallen-` | `antwerpen-antwerpen-kern-oude-stad-spaanse-wallen` |
| `antwerpen-dam-lobroekdok-schijnpoort` | `antwerpen-dam-dam-schijnpoort` |
| `antwerpen-t-eilandje` | `antwerpen-an-luchtbal-noord` |
| `antwerpen-t-fort` | `antwerpen-kleine-bareel` |
| `antwerpen-t-mestputteke` | `antwerpen-arena` |
| `gent-t-schaarken` | `gent-hutsepot` |
| `gent-binnenstad`, `gent-bloemekenswijk`, `gent-elisabethbegijnhof`, `gent-kanaaldorpen`, `gent-macharius-heirnis`, `gent-muide`, `gent-sluizeken-tolhuis-ham`, `gent-watersportbaan-ekkergem`, `gent-wondelgem` | No match. Their inhabitants occur nowhere in the Statbel data for Gent |

The first six have the same inhabitants under another name. The nine Gent pages are the open question: decide with Jason which sectors each one covers, before giving them figures. Wondelgem comes first, because the new design is made for it. Candidate: `gent-gavers-wondelgem` (16,427) plus `gent-wondelgemse-meersen` (1,411), against 18,212 on the page. Page URLs do not change.

What to do:
1. **Stop the agents inventing numbers.** The researcher is done: its queries match the database and unknown values stay null. Still open is the writer, whose output format still requires every address field. A statistic may only appear in output when the researcher's query returned it. Replace the example values in the prompt and example files with obviously fake placeholders or nulls, and add a check in the pipeline that compares every numeric statistic in the writer's output with the researcher's input.
2. Replace every price with the value from the database, or null.
3. Where Statbel publishes no figure, the page says "te weinig verkopen om te publiceren". No €0, no empty tile. None of the 91 pages needs this now: all eight municipalities have a price. `pricePerSqm` and `availableHomes` have no source at all, so those tiles go.
4. Remove "Unnamed" and other null leftovers from rendered output. Take the addresses from `gis.pois`. `web/src/content/config.ts` still requires street and house number, so it has to allow null first.
5. **Add a data check that fails the build**: no price of 0, no "Unnamed", no null rendered as text, no number that is identical across two municipalities.
6. Map each page's sector to the Statbel 2025 sector codes, and to its wijk and deelgemeente. The database holds the 2024 sectors. Postcodes and inhabitants are checked, see the tables above.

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

The Lucide icons and July's changes go live on both halves in the same deploy, so they do not affect the comparison.

Release by 15 January. On 15 February, compare average position over the four weeks from 16 January, each half against its own four weeks before. New design ahead by one position or more: roll out to all pages. Within one position: roll out anyway. Behind by one or more: keep the old page.

So the release must not change anything on the control half except the Task 1 data fix.
