# Handoff — Buurtgids "Antwoord eerst" (Wondelgem)

Design: `Wonen in Wondelgem (Antwoord eerst).html` + `verdict/`. Build target: Astro, server-rendered HTML.

## SEO-constraints (hard requirements)

1. **Bewijs is altijd in de pagina.** Alle inhoud binnen ingeklapte claims (proza, itemlijsten, kaarten, pip-uitleg) wordt server-side gerenderd en staat in de initiële HTML. Inklappen is puur visueel (in dit prototype: `grid-template-rows: 0fr → 1fr` op `.va-claim-body`; in Astro mag ook `<details>`/`hidden until-found`). **Nooit** content pas na een klik laden.
2. **Entity-dragende koppen.** Elke claimkop noemt entiteit + buurt + oordeel: "Dierenartsen in Wondelgem: dichtbij, maar dun". Patroon aanhouden voor alle claims, ook bij nieuwe buurten.
3. **Kopstructuur.** Eén H1 ("Wonen in Wondelgem met een hond", query-vormig). Claims = H2 (in dit prototype: `h2 > button` zodat de kop klikbaar is zonder de hiërarchie te breken). Plekken/datapunten binnen een claim = H3. Ook "Voor wie…", "Twijfel je nog?…", "Baasjes helpen baasjes" zijn H2.
4. **Verdictzin = snippet.** De eerste zin onder de score is een zelfstandig antwoord op "is Wondelgem een goede buurt voor hondenbaasjes?" — geen context nodig. Bij nieuwe buurten dit patroon bewaken: Ja/Nee/Ja-maar + drie concrete redenen + de zwakte.

## Score: GEEN aggregateRating

De pootscore (4/5) is redactioneel/visueel. **Niet** markeren als `schema.org/aggregateRating` (of Review-rating) — het is geen verzameling gebruikersreviews en zou een penalty riskeren. Footer vermeldt dit ook ("redactioneel, geen consumentenreview").

## Variabele data

- Claims degraderen per aantal: 3 items (losloop), 1 item (dierenartsen — "dichtbij, maar dun", met spoed-caveat), 2 items (winkels). Bij 0 items toont de claim de `leeg`-copy en dashed "unknown" pips; de horeca-claim is het permanente voorbeeld: **geen data = niet gescoord**, met doorverwijzing naar de vragenlijst.
- Test in het prototype via Tweaks (sliders voor de drie aantallen).
- Pips per claim zitten in `verdict/verdict-data.js`; gewichten: losloop 25 %, groen 20 %, zorg 15 %, prijs 15 %, OV 15 %, winkels 10 %. Horeca ongescoord.

## Overig

- Kaarten zijn placeholders (`VaMiniMap`); posities indicatief. Vervangen door echte kaartcomponent met dezelfde nummer-lijst-koppeling.
- Vergelijkingstabel: eerste kolom = eigen buurt (groen gemarkeerd), max 3 buurtkolommen, koppen mogen afbreken (`hyphens: auto`, `lang="nl"`).
- Drie gebieden (verdict / huizen / bewoners) als tabs in dit prototype; in Astro waarschijnlijk aparte URL's (`/wondelgem/`, `/wondelgem/huizen/`, `/wondelgem/bewoners/`) met dezelfde tabbalk als navigatie.
- Cijfers zijn plausibele voorbeelddata; bronnen in de footer. "Honden per 100 huishoudens" is expliciet een schatting.
