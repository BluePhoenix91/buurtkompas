# Buurtkompas Design System

**Buurtkompas** — hyper-local neighborhood guides for dog owners in Gent, Belgium. Helps dog owners find the right buurt with street-level info: green space, safety, walking routes, dog-friendly amenities, and links to property searches. Dutch-language. ~12 neighborhood guide pages plus a browsable home page.

**Sources provided:** no codebase, Figma, or existing brand — this is a fresh, from-scratch identity. One asset was uploaded: `uploads/stamp_texture_paw_prints 1.png` (hand-stamped yellow paw prints, copied to `assets/paw-stamps.png`); its warm yellow anchors the accent color.

## Design direction: "Veldgids" (field guide)

A knowledgeable local friend who did the homework. Editorial field-guide aesthetic: warm paper backgrounds, deep kompas-green, stamp-yellow accents, hairline borders instead of shadows, monospace for data so numbers feel measured, not decorative. Not a corporate real-estate portal, not a cutesy pet brand.

## CONTENT FUNDAMENTALS

- **Language:** Dutch (Flemish register). Informal **je/jouw**, never "u". The brand speaks as "we" sparingly; mostly it just tells you things.
- **Tone:** a local friend who knows every street — warm, specific, direct. Confidence comes from specificity: name the park, count the fountains, cite the source.
  - ✅ "Het Citadelpark heeft de enige omheinde hondenweide binnen de stadsring — 's ochtends voor 9u is het er rustig."
  - ❌ "Deze wijk is ideaal voor hondenliefhebbers!" (vague, salesy)
- **Casing:** sentence case everywhere, including headings and buttons ("Bekijk de gids", not "Bekijk De Gids"). Uppercase only for small tracked labels (section eyebrows, tag categories).
- **Numbers are content:** always concrete — "3 hondenweides · 1,2 km tot het park". Use the data mono font. Every stat carries a source or date where possible ("Stad Gent, 2025").
- **No emoji.** Warmth comes from wording and the paw-stamp motif, not 🐶.
- **Dog vocabulary:** natural, not cutesy — "je hond", "viervoeter" occasionally; never "pupper"-style diminutives.
- **Buurt names are heroes:** Patershol, Sint-Amandsberg, Brugse Poort, Macharius-Heirnis, Muide-Meulestede… always spelled as locals do.

## VISUAL FOUNDATIONS

- **Colors:** paper `#F7F4EC` page background, `#FFFDF8` cards. Primary **kompasgroen** `#2E5C3F` (buttons, links, brand surfaces). Accent **stempelgeel** `#F6C445` (highlights, scores, the paw motif). **Gentse baksteen** `#C4552D` for warm alerts/poor scores; **leiewater** `#3D6B8E` for water/route tags. Ink text `#1F2A23` (green-tinted near-black). Full tokens in `tokens/colors.css`.
- **Type:** Bricolage Grotesque (display, 700–800, tracking -0.02em), Instrument Sans (body, 1.55 line-height), Spline Sans Mono (all data: stats, distances, counts). Mobile-first scale in `tokens/typography.css`.
- **Backgrounds:** flat warm paper. No gradients. The paw-stamp texture (`assets/paw-stamps.png`) is used sparingly as a corner accent on brand-green or paper surfaces at low scale — never tiled across whole pages.
- **Borders & shadows:** flat field-guide look. 1px hairline borders (`--line-1` #DED8C6) define cards; **no card shadows**. Only floating elements (popovers, sticky bars) get `--shadow-lift`.
- **Corner radii:** 6px small, 10px inputs/buttons, 14px cards, pills for tags.
- **Cards:** `--surface-card` + 1px `--border-default`, radius 14px, padding 20px. Hover: border darkens to `--ink-300` and background stays put — no lift/scale.
- **Hover states:** darker color (green-600 → green-700 on buttons; underline strengthens on links). **Press:** darker again (green-800), no shrink.
- **Animation:** restrained. 120–200ms ease-out color/border transitions only. No bounces, no entrance choreography.
- **Layout:** mobile-first, single column that graduates to a 2–3 col card grid ≥768px. Max content width 1080px, 20px side padding. Data blocks stay scannable: label-over-value stat groups, tag rows that wrap.
- **Transparency/blur:** essentially none; solid surfaces only.
- **Imagery:** photos of streets/parks/dogs should be warm, daylight, candid — no stocky studio shots. Where no photo exists, use a flat green or paper block with the paw-stamp accent, never illustration-slop.
- **Scores:** 1–5 "poot" scores rendered as filled paw dots in stempelgeel; below 3 uses baksteen. Data always in mono.

## ICONOGRAPHY

- No icon set was provided. We use **Lucide** (CDN, `lucide.dev`) — 1.5px stroke outline icons that match the field-guide line weight. Common glyphs: `map-pin`, `trees`, `route`, `shield-check`, `dog` (via `paw-print`), `droplets`, `home`, `arrow-right`.
- Load: `<script src="https://unpkg.com/lucide@latest"></script>` + `lucide.createIcons()`, or inline the specific SVGs.
- Icons are always paired with text labels in UI; never icon-only except IconButton with aria-label.
- **No emoji, no hand-drawn SVG.** The only illustrative asset is `assets/paw-stamps.png`.
- **Logo: none was provided and none was created.** Wordmark = "Buurtkompas" set in Bricolage Grotesque 800, ink or paper color, optionally preceded by nothing. Note the absence; supply a real mark to replace it.

## Fonts flag

No font binaries were provided. `tokens/fonts.css` loads **Bricolage Grotesque, Instrument Sans, Spline Sans Mono from Google Fonts** — nearest-match substitutions chosen for the brand. If you have licensed brand fonts, share the files and we'll swap them in as `@font-face`.

## Index

- `styles.css` — global entry; imports everything under `tokens/`.
- `tokens/` — `colors.css`, `typography.css`, `spacing.css`, `fonts.css`, `base.css`.
- `assets/` — `paw-stamps.png` (uploaded texture).
- `guidelines/` — foundation specimen cards (Design System tab).
- `components/core/` — Button, IconButton, Input, Select, Tag, Badge.
- `components/data/` — Stat, PawScore, FactRow.
- `components/cards/` — BuurtCard, RouteCard.
- `ui_kits/web/` — Buurtkompas website: browsable home + neighborhood guide screen (`index.html`).
- `SKILL.md` — agent skill entry point.

## Intentional additions

Standard-set run (no source inventory). Product-specific components added because the content demands them: **Stat / FactRow** (credible data blocks), **PawScore** (1–5 rating), **BuurtCard / RouteCard** (core browse units).
