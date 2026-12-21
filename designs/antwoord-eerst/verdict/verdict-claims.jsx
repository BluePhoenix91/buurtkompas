/* Buurtkompas — "Antwoord eerst": claims met uitklapbaar bewijs.
   SEO-regel: alle bewijs staat ALTIJD in de DOM; dicht = visueel ingeklapt (grid-rows 0fr). */

function VaChevron() {
  return (
    <svg className="va-chev" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <path d="m6 9 6 6 6-6" />
    </svg>
  );
}

function VaClaim({ claim, count, open, onToggle }) {
  const items = claim.items.slice(0, count);
  const isLeeg = items.length === 0;
  const pips = isLeeg && claim.soort !== "leeg" ? ["unknown", "unknown", "unknown"] : claim.pips;
  const cnt = claim.soort === "leeg" || isLeeg ? "nog geen data" : claim.countLabel(items.length);
  const isPlaats = claim.soort === "plaatsen";
  return (
    <article className={"va-claim" + (open ? " is-open" : "")} data-screen-label={"Claim · " + claim.id}>
      <h2 className="va-claim-h2">
        <button className="va-claim-head" aria-expanded={open} onClick={onToggle}>
          <VaPips pips={pips} />
          <span className="va-claim-titel">{claim.titel}</span>
          <span className="va-claim-cnt">{cnt}</span>
          <VaChevron />
        </button>
      </h2>
      <div className="va-claim-body">
        <div className="va-claim-inner">
          <div className="va-claim-content">
            <p className="va-claim-prose">{isLeeg && claim.soort !== "leeg" ? claim.leeg : claim.prose}</p>
            {!isLeeg && (
              <ul className={"va-items" + (claim.soort === "data" ? " va-datarows" : "")}>
                {items.map((it, i) => (
                  <li key={it.naam} className="va-item">
                    <span className="va-item-nr">{isPlaats ? i + 1 : "·"}</span>
                    <div>
                      <h3>{it.naam}</h3>
                      <div className="va-item-meta">{it.meta}</div>
                      {it.detail && <div className="va-item-detail">{it.detail}</div>}
                    </div>
                  </li>
                ))}
              </ul>
            )}
            {claim.caveat && !isLeeg && <span className="va-caveat">⚠ {claim.caveat}</span>}
            {isPlaats && !isLeeg && (
              <VaMiniMap height={150} markers={items.map((it) => ({ x: it.pos.x, y: it.pos.y, label: it.naam }))}
                caption={"Nummers verwijzen naar de lijst — kaart volgt"} />
            )}
            <p className="va-pipuitleg">{claim.pipUitleg}</p>
          </div>
        </div>
      </div>
    </article>
  );
}

function VaClaims({ b, counts }) {
  const [openIds, setOpenIds] = React.useState({ losloop: true });
  const toggle = (id) => setOpenIds((s) => ({ ...s, [id]: !s[id] }));
  return (
    <section className="va-claims" data-screen-label="Verdict · Claims">
      <div className="va-claims-kop">
        <h2 style={{ fontFamily: "var(--font-data)", fontSize: 12, textTransform: "uppercase", letterSpacing: "0.08em", color: "var(--text-muted)", fontWeight: 700 }}>Het bewijs, claim per claim</h2>
        <p>Elke rij pips verklaart een stuk van de score. Klap open voor de plekken, de straten en de kaart.</p>
      </div>
      {b.claims.map((c) => (
        <VaClaim key={c.id} claim={c}
          count={counts[c.id] !== undefined ? counts[c.id] : c.items.length}
          open={!!openIds[c.id]} onToggle={() => toggle(c.id)} />
      ))}
    </section>
  );
}

function VaVergelijk({ b }) {
  const v = b.vergelijk;
  return (
    <section className="va-sectie" data-screen-label="Verdict · Vergelijk">
      <h2>{v.kop}</h2>
      <p className="va-sectie-intro">{v.intro}</p>
      <div className="va-cmp-wrap">
        <table className="va-cmp" lang="nl">
          <thead>
            <tr>
              <th scope="col"><span style={{ position: "absolute", clip: "rect(0 0 0 0)" }}>Kenmerk</span></th>
              {v.kolommen.map((k, i) => <th key={k} scope="col" className={i === 0 ? "va-cmp-self" : ""}>{k}</th>)}
            </tr>
          </thead>
          <tbody>
            {v.rijen.map((r) => (
              <tr key={r.label}>
                <td>{r.label}</td>
                {r.waarden.map((w, i) => <td key={i} className={i === 0 ? "va-cmp-self" : ""}>{w}</td>)}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <p className="va-cmp-voetnoot">{v.voetnoot}</p>
    </section>
  );
}

function VaCommunity({ b }) {
  const { Button } = window.BuurtkompasDesignSystem_348a35;
  const c = b.community;
  return (
    <section id="doe-mee" className="va-community" data-screen-label="Verdict · Doe mee">
      <img src={(window.__resources && window.__resources.pawStamps) || "assets/paw-stamps.png"} alt="" className="va-community-stamps" />
      <h2>{c.kop}</h2>
      <p>{c.tekst}</p>
      <div className="va-community-vragen">
        {c.vragen.map((v, i) => <span key={i} className="va-community-vraag">{v}</span>)}
      </div>
      <div className="va-community-actie">
        <Button variant="accent">{c.knop}</Button>
        <span className="va-community-duur">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--green-200)" strokeWidth="1.5" strokeLinecap="round" aria-hidden="true"><circle cx="12" cy="12" r="10" /><path d="M12 6v6l4 2" /></svg>
          {c.duur}
        </span>
      </div>
      <p className="va-community-privacy">{c.privacy}</p>
    </section>
  );
}

Object.assign(window, { VaClaims, VaVergelijk, VaCommunity });
