// ============================================================
// ResultCard.jsx
// ============================================================
// Affiche le résultat complet de l'analyse Gemini :
//   - En-tête coloré (nom de l'objet + badge d'impact)
//   - Barre de score carbone animée
//   - Estimation CO2
//   - Alternative écologique générale
//   - Contexte local (marchés locaux, pratiques traditionnelles)
//   - 3 conseils pratiques adaptés aux environnements locaux
//   - Bouton pour recommencer
//
// Props :
//   result  → objet AnalysisResult retourné par l'API
//   onReset → fonction pour revenir à l'état initial
// ============================================================

export default function ResultCard({ result, onReset }) {

  // Convertit impactLevel en classe CSS
  // Utilisé pour la couleur de l'en-tête, du badge, et de la barre
  const levelToClass = (level) => ({
  "Faible": "low", "Low": "low",
  "Moyen": "medium", "Medium": "medium",
  "Élevé": "high", "High": "high",
  "Très élevé": "very-high", "Very High": "very-high",
}[level] ?? "medium");

  const cls = levelToClass(result.impactLevel);

  return (
    <div className="result-card">

      {/* =====================================================
          EN-TÊTE — couleur de fond selon l'impact
          ===================================================== */}
      <div className={`result-header ${cls}`}>
        {/* Emoji retourné par Gemini (🌿, 🌱, ⚠️, ou 🔴) */}
        <span className="result-emoji">{result.impactEmoji}</span>

        <div>
          {/* Nom de l'objet détecté */}
          <p className="result-name">{result.objectName}</p>

          {/* Badge d'impact coloré */}
          <span className={`impact-badge ${cls}`}>
            Impact {result.impactLevel}
          </span>
        </div>
      </div>

      {/* =====================================================
          CORPS — les données détaillées
          ===================================================== */}
      <div className="result-body">

        {/* ——— SCORE CARBONE ——— */}
        <div style={{ marginBottom: "1.5rem" }}>
          <div className="score-row">
            <span>Score carbone</span>
            <span className="score-num">{result.carbonScore} / 100</span>
          </div>

          {/* Barre de progression — la largeur est animée via CSS transition */}
          <div className="bar-bg">
            <div
              className={`bar-fill ${cls}`}
              style={{ width: `${result.carbonScore}%` }}
            />
          </div>

          <p className="co2-label">Estimation : {result.co2Estimate}</p>
        </div>

        {/* ——— ALTERNATIVE ÉCOLOGIQUE GÉNÉRALE ——— */}
        <div className="eco-box">
          <span className="eco-icon">🌱</span>
          <div>
            <p className="eco-label">Alternative écologique</p>
            <p className="eco-text">{result.ecoAlternative}</p>
          </div>
        </div>

        {/* ——— CONTEXTE LOCAL ——— */}
        {/* Ce bloc est le point fort unique d'EcoLens :
            des conseils réalistes pour les environnements
            comme Haïti où les solutions "classiques" n'existent pas */}
        {result.localContext && (
          <div className="local-box">
            <span className="eco-icon">🏪</span>
            <div>
              <p className="local-label">Dans ton contexte local</p>
              <p className="local-text">{result.localContext}</p>
            </div>
          </div>
        )}

        {/* ——— CONSEILS PRATIQUES ——— */}
        <p className="tips-title">💡 3 conseils pour réduire ton impact</p>

        {/* result.tips est un tableau de 3 strings retourné par Gemini */}
        {result.tips.map((tip, i) => (
          <div key={i} className="tip-row">
            <span className="tip-num">{i + 1}</span>
            <span>{tip}</span>
          </div>
        ))}
      </div>

      {/* =====================================================
          FOOTER — bouton nouvelle analyse
          ===================================================== */}
      <div className="result-footer">
        <button className="btn-new" onClick={onReset}>
          📷 Analyser une autre image
        </button>
      </div>
    </div>
  );
}