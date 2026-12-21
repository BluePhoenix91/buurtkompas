/* Buurtkompas — Wondelgem "Antwoord eerst" content. Editorial voice (longread register). */
window.VERDICT_WONDELGEM = {
  naam: "Wondelgem",
  postcode: "9032",
  h1: "Wonen in Wondelgem met een hond",
  score: 4,
  /* Standalone snippet: direct answer, no context needed */
  verdictZin: "Ja: Wondelgem is een goede buurt om met een hond te wonen. Drie losloopweides op wandelafstand, een tuin als norm en het centrum op twaalf minuten — alleen de dierenzorg is dun: één praktijk in de buurt, spoed erbuiten.",
  methodologie: "De pootscore is het gewogen gemiddelde van de zes gescoorde claims hieronder; losloop en groen wegen samen het zwaarst (45%), want daarvoor verhuis je. Cijfers: Statbel en Stad Gent, 2025. Wandeltijden vanaf de kerk aan de Vroonstalledries.",
  fitJa: [
    "je hond elke dag los moet kunnen rennen",
    "je een tuin wil zonder de stad los te laten",
    "rust je meer waard is dan uitgaansleven",
  ],
  fitNee: [
    "je 's avonds stad om de hoek wil",
    "je geen auto hebt voor een spoedgeval",
    "je klein en goedkoop zoekt om te starten",
  ],

  claims: [
    {
      id: "losloop", titel: "Losloopweides in Wondelgem: binnen tien minuten los",
      pips: ["full", "full", "full"], gewicht: "25%",
      pipUitleg: "Weegt 25% mee · volle score: drie zones, waarvan één volledig omheind en dag en nacht open.",
      prose: "Wondelgem is een buurt waar de riem vaker in je zak zit dan in je hand. Vanaf de kerk aan de Vroonstalledries sta je in acht minuten op de weide van Lange Velden — 's ochtends de sociale hotspot van de buurt — en wie variatie wil, wandelt door naar het Westergempark of het Liefkensbos. Drie plekken, drie karakters: van veilig omheind rennen tot snuffelen tussen de bomen.",
      leeg: "Wondelgem heeft (nog) geen officiële losloopzone; de dichtstbijzijnde ligt in het Domein Claeys-Bouüaert in Mariakerke, op twaalf minuten fietsen. Dat kost pips.",
      countLabel: (n) => n === 1 ? "1 weide" : n + " weides",
      soort: "plaatsen",
      items: [
        { naam: "Hondenweide Lange Velden", meta: "Botestraat 98 · ± 8 min wandelen", detail: "2.400 m² · volledig omheind · open 24/7", pos: { x: 38, y: 30 } },
        { naam: "Hondenweide Westergempark", meta: "Vroonstalledries 40 · ± 12 min wandelen", detail: "900 m² · omheind (laag hek) · tot zonsondergang", pos: { x: 62, y: 55 } },
        { naam: "Losloopzone Liefkensbos", meta: "Liefkensstraat · ± 15 min wandelen", detail: "5.600 m² · niet omheind — goede terugroep nodig", pos: { x: 24, y: 68 } },
      ],
    },
    {
      id: "zorg", titel: "Dierenartsen in Wondelgem: dichtbij, maar dun",
      pips: ["full", "half", "off"], gewicht: "15%",
      pipUitleg: "Weegt 15% mee · anderhalve pip: topkwaliteit op wandelafstand, maar geen tweede adres en geen spoed in de buurt.",
      caveat: "Spoed buiten de openingsuren: kliniek aan de Gasmeterlaan, ± 10 min met de auto.",
      prose: "Eén praktijk heeft de buurt maar — al is het meteen de best beoordeelde van Gent-Noord. Praktijk De Lieve zit op zes minuten wandelen in de Botestraat en houdt een eigen spoedlijn aan. Valt er buiten de uren iets voor, dan rijd je naar de spoedkliniek aan de Gasmeterlaan: tien minuten met de auto, en precies daarom ontbreekt hier een pip.",
      leeg: "Geen dierenarts in Wondelgem zelf: bewoners rijden naar Mariakerke of de Gasmeterlaan, ± 10 minuten. Voor een buurt met zoveel honden is dat de zwakste plek denkbaar.",
      countLabel: (n) => n === 1 ? "1 praktijk" : n + " praktijken",
      soort: "plaatsen",
      items: [
        { naam: "Dierenartsenpraktijk De Lieve", meta: "Botestraat 45 · ± 6 min wandelen", detail: "★ 4,8 (127 beoordelingen) · eigen spoedlijn", pos: { x: 44, y: 44 } },
        { naam: "Dierenkliniek Gent-Noord", meta: "Evergemsesteenweg 182 · ± 9 min fietsen", detail: "★ 4,6 (84 beoordelingen)", pos: { x: 70, y: 26 } },
        { naam: "Praktijk Vroonstalle", meta: "Vroonstalledries 11 · ± 11 min wandelen", detail: "nog geen beoordelingen", pos: { x: 58, y: 62 } },
      ],
    },
    {
      id: "winkels", titel: "Dierenwinkels in Wondelgem: boodschappen zonder auto",
      pips: ["full", "full", "off"], gewicht: "10%",
      pipUitleg: "Weegt 10% mee · twee pips: alles te voet bereikbaar, maar voor de grote zakken blijft de fiets handig.",
      prose: "Voer, een nieuwe lijn of die ene mand die wél standhoudt: het kan hier allemaal te voet. Tom&Co aan de Evergemsesteenweg is de vaste stop, 't Pootje in de Vierweegsestraat het kleinere alternatief waar ze je hond bij naam kennen. Alleen wie per maand inslaat, neemt de fiets.",
      leeg: "Geen dierenwinkel in de buurt zelf: de dichtstbijzijnde zit aan de Brugse Vaart in Mariakerke, tien minuten fietsen.",
      countLabel: (n) => n === 1 ? "1 winkel" : n + " winkels",
      soort: "plaatsen",
      items: [
        { naam: "Tom&Co Wondelgem", meta: "Evergemsesteenweg 12 · ± 7 min wandelen", detail: "★ 4,5 (89 beoordelingen)", pos: { x: 52, y: 38 } },
        { naam: "Dierenspeciaalzaak 't Pootje", meta: "Vierweegsestraat 3 · ± 11 min wandelen", detail: "nog geen beoordelingen · streekvoer", pos: { x: 34, y: 52 } },
        { naam: "Aveve Wondelgem", meta: "Industrieweg 108 · ± 9 min fietsen", detail: "★ 4,3 (41 beoordelingen)", pos: { x: 74, y: 70 } },
        { naam: "Hondenkapsalon Vachtwerk", meta: "Kapiteinstraat 7 · ± 5 min wandelen", detail: "★ 4,9 (23 beoordelingen)", pos: { x: 46, y: 24 } },
      ],
    },
    {
      id: "groen", titel: "Groen in Wondelgem: elke dag een andere route",
      pips: ["full", "full", "full"], gewicht: "20%",
      pipUitleg: "Weegt 20% mee · volle score: vier routes vanaf de kerk, geen enkele drukke oversteek.",
      prose: "De Lieve is de ruggengraat van het wandelleven hier: het jaagpad brengt je in één rechte lijn tot aan de Bourgoyen zonder één drukke straat over te steken. Daarrond liggen het Westergempark voor het korte rondje, de meersen achter Lange Velden voor de lange, en het Liefkensbos voor dagen met zon. Een week lang elke dag een andere route — zonder auto.",
      leeg: "Weinig aaneengesloten groen in de buurt zelf; wandelen betekent hier de fiets of de auto nemen naar de Bourgoyen.",
      countLabel: (n) => n + " routes",
      soort: "plaatsen",
      items: [
        { naam: "Jaagpad langs de Lieve", meta: "instap Kolegemstraat · ± 4 min wandelen", detail: "vlak, autovrij, tot in de Bourgoyen (5,5 km)", pos: { x: 30, y: 20 } },
        { naam: "Westergempark", meta: "Vroonstalledries · ± 12 min wandelen", detail: "het korte rondje: 20 min, verhard", pos: { x: 62, y: 55 } },
        { naam: "Meersen Lange Velden", meta: "achter de Botestraat · ± 10 min wandelen", detail: "gras en knuppelpaden, nat in de winter", pos: { x: 40, y: 26 } },
        { naam: "Liefkensbos", meta: "Liefkensstraat · ± 15 min wandelen", detail: "schaduw in de zomer, veel snuffelwerk", pos: { x: 24, y: 68 } },
      ],
    },
    {
      id: "prijs", titel: "Woningprijzen in Wondelgem: betaalbaar voor de ruimte",
      pips: ["full", "full", "half"], gewicht: "15%",
      pipUitleg: "Weegt 15% mee · tweeënhalve pip: onder het Gentse gemiddelde, maar de instap blijft stevig.",
      prose: "Voor de prijs van een rijhuis binnen de stadsring koop je hier een huis mét tuin — en een tuin is in Wondelgem geen luxe maar de norm. De mediaan ligt op € 365.000, zo'n € 45.000 onder het Gentse gemiddelde. Ruimte is het argument: binnen én buiten.",
      leeg: "Nog geen betrouwbare prijsdata voor deze buurt.",
      countLabel: () => "Statbel 2025",
      soort: "data",
      items: [
        { naam: "Mediaanprijs woning", meta: "€ 365.000", detail: "Gent: € 410.000" },
        { naam: "Prijs per m²", meta: "€ 2.850", detail: "Gent: € 3.150" },
        { naam: "Te koop met tuin", meta: "34 woningen", detail: "juli 2026" },
      ],
    },
    {
      id: "ov", titel: "Openbaar vervoer in Wondelgem: vlot naar 't centrum",
      pips: ["full", "full", "off"], gewicht: "15%",
      pipUitleg: "Weegt 15% mee · twee pips: overdag uitstekend, na 22u dunt het aanbod snel uit.",
      prose: "Tram 1 rijdt van de Industrieweg via de Wondelgemstraat recht naar de Korenmarkt, en station Wondelgem zet je in acht minuten op Gent-Sint-Pieters. Wie in het centrum werkt, laat de auto staan; wie 's nachts thuiskomt, kijkt beter eerst naar de laatste rit.",
      leeg: "Geen tram of station in de buurt; alles hangt hier aan de bus en de fiets.",
      countLabel: () => "tram · trein · 3 buslijnen",
      soort: "data",
      items: [
        { naam: "Tram 1", meta: "± 12 min naar Korenmarkt", detail: "elke 8 min overdag" },
        { naam: "Station Wondelgem", meta: "± 8 min naar Gent-Sint-Pieters", detail: "2× per uur" },
        { naam: "Bus 55 · 57 · 58", meta: "richting Evergem en Dampoort", detail: "'s avonds beperkt" },
      ],
    },
    {
      id: "horeca", titel: "Hondvriendelijke horeca in Wondelgem: nog geen data",
      pips: ["unknown", "unknown", "unknown"], gewicht: null,
      pipUitleg: "Telt nog niet mee in de pootscore.",
      prose: "Welke cafés zetten een waterbak buiten, op welk terras mag je hond mee aanschuiven? Woon je hier? Vijf minuten invullen hieronder, en de volgende lezer weet het.",
      leeg: null, soort: "leeg", items: [],
    },
  ],

  vergelijk: {
    kop: "Twijfel je nog? Vergelijk met twee alternatieven",
    intro: "Mariakerke is de groenere, duurdere buur; Sint-Amandsberg het stedelijkere spiegelbeeld aan de oostkant.",
    kolommen: ["Wondelgem", "Mariakerke", "Sint-Amandsberg"],
    rijen: [
      { label: "Pootscore", waarden: ["4/5", "4/5", "3,5/5"], hoogste: 0 },
      { label: "Losloopweides", waarden: ["3", "2", "2"], hoogste: 0 },
      { label: "Dierenartsen", waarden: ["1", "3", "4"], hoogste: 2 },
      { label: "Mediaanprijs", waarden: ["€ 365k", "€ 410k", "€ 345k"], hoogste: null },
      { label: "Naar het centrum", waarden: ["12 min", "15 min", "10 min"], hoogste: null },
    ],
    voetnoot: "Zelfde methode, zelfde bronnen. Lees ook het verdict van Mariakerke en Sint-Amandsberg.",
  },

  community: {
    kop: "Baasjes helpen baasjes",
    tekst: "Woon je in Wondelgem met een hond? Vertel toekomstige baasjes waar het gras het zachtst is en welke straat je beter mijdt.",
    vragen: ["Welke horeca laat je hond binnen?", "Wat is jouw vaste route?", "Welke plek missen we?"],
    duur: "± 5 minuten",
    knop: "Vul de vragenlijst in",
    privacy: "Je antwoorden verschijnen anoniem in de gids.",
  },

  huizen: {
    kop: "Een huis zoeken in Wondelgem",
    intro: "Buurtkompas is geen zoekertjessite. We sturen je door naar de grote portalen, met de filters die voor baasjes het verschil maken: een tuin, een terras, ruimte.",
    links: [
      { titel: "Woningen met tuin", tekst: "De klassieker voor baasjes: een eigen stuk gras achter de deur. In Wondelgem heeft het merendeel van de woningen er een.", aantal: "34 te koop", featured: true },
      { titel: "Woningen met terras", tekst: "Voor wie appartement-fijn woont: een terras voor de luie zondagochtend.", aantal: "11 te koop", featured: false },
      { titel: "Ruime woningen (150 m²+)", tekst: "Grote hond, groot huis. Ruimte binnen én meestal ook buiten.", aantal: "9 te koop", featured: false },
    ],
    noot: "Goed om te weten: de filters werken op postcodeniveau (9032), dus resultaten kunnen ook woningen net buiten Wondelgem tonen.",
  },

  bewoners: {
    kop: "Wie woont er in Wondelgem?",
    intro: "Een gezinsbuurt in cijfers: veel dertigers en veertigers met kinderen, een tuin, en opvallend vaak een hond. De grijze streep is telkens het Gentse gemiddelde.",
    leeftijd: {
      kop: "Leeftijdsopbouw", bron: "Stad Gent — buurtmonitor, 2025",
      rijen: [
        { label: "0–17 jaar", pct: 21, gent: 18 },
        { label: "18–39 jaar", pct: 26, gent: 34 },
        { label: "40–64 jaar", pct: 33, gent: 30 },
        { label: "65-plussers", pct: 20, gent: 18 },
      ],
    },
    huishoudens: {
      kop: "Huishoudens", bron: "Stad Gent — buurtmonitor, 2025",
      rijen: [
        { label: "Gezinnen met kinderen", pct: 38, gent: 29 },
        { label: "Koppels zonder kinderen", pct: 30, gent: 28 },
        { label: "Alleenwonenden", pct: 32, gent: 43 },
      ],
    },
    stats: [
      { label: "Inwoners", value: "15.240", source: "Stad Gent, 2025" },
      { label: "Groei sinds 2015", value: "+6,2%", source: "Stad Gent, 2025" },
      { label: "Honden per 100 huishoudens", value: "± 23", source: "schatting o.b.v. hondenbelasting-archief" },
    ],
    noot: "Waarom dit telt voor een baasje: veel gezinnen en 65-plussers betekent leven op straat overdag — en dus sociale wandelingen. Het lage aandeel alleenwonenden verklaart de rust na tien uur 's avonds.",
  },

  bronnen: [
    "Statbel — vastgoedprijzen per gemeente, 2025",
    "Stad Gent — buurtmonitor, 2025",
    "Google-beoordelingen, opgehaald juli 2026",
    "OpenStreetMap: adressen en wandeltijden",
  ],
};
