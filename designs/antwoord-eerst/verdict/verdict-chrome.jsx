/* Buurtkompas — "Antwoord eerst": chrome (header, tabs, minimap, footer) + verdict rail */

function VaHeader() {
  return (
    <header className="va-header">
      <div className="va-container va-header-inner">
        <a href="#" onClick={(e) => e.preventDefault()} className="va-wordmark">Buurtkompas</a>
        <nav className="va-topnav">
          <a href="#" onClick={(e) => e.preventDefault()}>Alle buurten</a>
          <a href="#" onClick={(e) => e.preventDefault()}>Over</a>
        </nav>
      </div>
    </header>
  );
}

const VA_AREAS = [
  { id: "verdict", label: "Het verdict" },
  { id: "huizen", label: "Huizen" },
  { id: "bewoners", label: "Bewoners" },
];

function VaAreaNav({ area, onArea }) {
  return (
    <div className="va-areanav">
      <div className="va-container">
        <div className="va-tabs" role="tablist" aria-label="Onderdelen van deze pagina">
          {VA_AREAS.map((a) => (
            <button key={a.id} role="tab" aria-selected={area === a.id}
              className={"va-tab" + (area === a.id ? " is-active" : "")}
              onClick={() => onArea(a.id)}>{a.label}</button>
          ))}
        </div>
      </div>
    </div>
  );
}

function VaMiniMap({ markers = [], height = 150, caption }) {
  return (
    <figure className="va-map" style={{ height }}>
      <div className="va-map-water" aria-hidden="true"></div>
      {markers.map((m, i) => (
        <span key={i} className="va-map-marker" style={{ left: m.x + "%", top: m.y + "%" }} title={m.label}>{i + 1}</span>
      ))}
      <figcaption className="va-map-caption">{caption || "Kaart volgt — posities indicatief"}</figcaption>
    </figure>
  );
}

function VaPips({ pips, size = 10 }) {
  return (
    <span className="va-pips" aria-hidden="true">
      {pips.map((p, i) => <span key={i} className={"va-pip" + (p !== "full" ? " " + p : "")}></span>)}
    </span>
  );
}

const stampsSrc = () => (window.__resources && window.__resources.pawStamps) || "assets/paw-stamps.png";

function VaVerdictPanel({ b, onHuizen }) {
  const { Button } = window.BuurtkompasDesignSystem_348a35;
  return (
    <section className="va-verdict" data-comment-anchor="verdict-panel" data-screen-label="Verdict · Pootscore">
      <img src={stampsSrc()} alt="" className="va-verdict-stamps" />
      <span className="va-kicker">Ons verdict · Wondelgem, Gent</span>
      <div className="va-score">
        <span className="va-pawrow" role="img" aria-label={b.score + " op 5"}>
          {[0, 1, 2, 3, 4].map((i) => <span key={i} className={"va-paw" + (i < b.score ? "" : " off")}></span>)}
        </span>
        <b>{b.score} / 5</b>
      </div>
      <h1>{b.h1}</h1>
      <p className="va-verdict-zin">{b.verdictZin}</p>
      <p className="va-quickfacts">Postcode {b.postcode} · 15.240 inwoners · noordrand van Gent</p>
      <div className="va-methode">
        <b>Hoe we scoren</b>
        <p>{b.methodologie}</p>
      </div>
      <div className="va-verdict-cta">
        <Button variant="accent" size="sm" onClick={onHuizen}>34 huizen met tuin</Button>
        <Button variant="ghost" size="sm" style={{ color: "var(--paper-50)" }}
          onClick={() => { const el = document.getElementById("doe-mee"); if (el) window.scrollTo({ top: el.getBoundingClientRect().top + window.scrollY - 80, behavior: "smooth" }); }}>
          Doe mee (5 min)
        </Button>
      </div>
    </section>
  );
}

function VaFit({ b }) {
  return (
    <section className="va-fit" data-screen-label="Verdict · Past bij jou">
      <h2>Voor wie Wondelgem werkt — en voor wie niet</h2>
      <div className="va-fit-cols">
        <div className="ja">
          <h3>Past bij jou als…</h3>
          <ul>{b.fitJa.map((f, i) => <li key={i}>{f}</li>)}</ul>
        </div>
        <div className="nee">
          <h3>Minder als…</h3>
          <ul>{b.fitNee.map((f, i) => <li key={i}>{f}</li>)}</ul>
        </div>
      </div>
    </section>
  );
}

function VaFooter({ b }) {
  return (
    <footer className="va-footer">
      <img src={stampsSrc()} alt="" className="va-footer-stamps" />
      <div className="va-container va-footer-inner">
        <span className="va-footer-mark">Buurtkompas</span>
        <p>Buurtgidsen voor hondenbaasjes in Gent.</p>
        <h4>Bronnen voor deze gids</h4>
        <ul>{b.bronnen.map((s, i) => <li key={i}>{s}</li>)}</ul>
        <span className="va-footer-fine">© 2026 Buurtkompas · Gent</span>
      </div>
    </footer>
  );
}

Object.assign(window, { VaHeader, VaAreaNav, VaMiniMap, VaPips, VaVerdictPanel, VaFit, VaFooter });
