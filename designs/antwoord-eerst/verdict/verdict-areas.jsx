/* Buurtkompas — "Antwoord eerst": Huizen & Bewoners areas */

function VaHuizen({ b }) {
  const { Button, Badge } = window.BuurtkompasDesignSystem_348a35;
  const h = b.huizen;
  return (
    <div className="va-container va-area" data-screen-label="Huizen">
      <div className="va-area-kop">
        <span className="va-kicker" style={{ color: "var(--green-700)" }}>Huizen · Wondelgem</span>
        <h2 style={{ marginTop: 8 }}>{h.kop}</h2>
        <p>{h.intro}</p>
      </div>
      <div className="va-huizen-lijst">
        {h.links.map((l, i) => (
          <article key={i} className={"va-huis-card" + (l.featured ? " is-featured" : "")}>
            <div className="va-huis-kop">
              <h3>{l.titel}</h3>
              <span className="va-huis-aantal">{l.aantal}</span>
              {l.featured && <Badge tone="accent">Meest gekozen</Badge>}
            </div>
            <p>{l.tekst}</p>
            <Button variant={l.featured ? "primary" : "secondary"} size="sm">
              Bekijk het aanbod
              <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true"><path d="M7 7h10v10" /><path d="M7 17 17 7" /></svg>
            </Button>
          </article>
        ))}
      </div>
      <p className="va-noot">{h.noot}</p>
    </div>
  );
}

function VaBarBlok({ blok }) {
  return (
    <div className="va-demo-blok">
      <h3>{blok.kop}</h3>
      <span className="va-demo-bron">{blok.bron}</span>
      <div className="va-bars">
        {blok.rijen.map((r) => (
          <div key={r.label} className="va-bar-rij">
            <span className="va-bar-label">{r.label}</span>
            <span className="va-bar-track">
              <span className="va-bar-fill" style={{ width: r.pct + "%" }}></span>
              <span className="va-bar-gent" style={{ left: r.gent + "%" }} title={"Gent: " + r.gent + "%"}></span>
            </span>
            <span className="va-bar-val">{r.pct}%</span>
          </div>
        ))}
      </div>
      <span className="va-legende"><i></i>Gents gemiddelde</span>
    </div>
  );
}

function VaBewoners({ b }) {
  const { Stat } = window.BuurtkompasDesignSystem_348a35;
  const d = b.bewoners;
  return (
    <div className="va-container va-area" data-screen-label="Bewoners">
      <div className="va-area-kop">
        <span className="va-kicker" style={{ color: "var(--green-700)" }}>Bewoners · Wondelgem</span>
        <h2 style={{ marginTop: 8 }}>{d.kop}</h2>
        <p>{d.intro}</p>
      </div>
      <div className="va-demo-blok">
        <div className="va-demo-stats">
          {d.stats.map((s, i) => <Stat key={i} label={s.label} value={s.value} source={s.source} size="sm" />)}
        </div>
      </div>
      <VaBarBlok blok={d.leeftijd} />
      <VaBarBlok blok={d.huishoudens} />
      <p className="va-noot">{d.noot}</p>
    </div>
  );
}

Object.assign(window, { VaHuizen, VaBewoners });
