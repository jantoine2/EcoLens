import { useState } from "react";
import axios from "axios";
import ImageUploader from "./Components/ImageUploader";
import ResultCard from "./Components/ResultCard";
import "./index.css";

// App.jsx Root of Ecolens
// URL of Backend API

const API_URL = "http://localhost:5000/api/analyze";

export default function App() {
  const [isLoading, setIsLoading] = useState(false);
  const [result, setResult] = useState(null);
  const [error, setError] = useState(null);

  const handleAnalyze = async(file) => {
    setIsLoading(true);
    setError(null);
    setResult(null);

    const formData = new FormData();
    formData.append("image", file);

    try {
      const response = await axios.post(API_URL, formData, {
        headers: { "Content-Type": "multipart/form-data"},
        timeout: 35000,

      });

      setResult(response.data);
    } catch (err) {
      if (err.code === "ECONNABORTED") {
        setError("Timeout. Try using a smaller image.");

      } else if (err.code === "ERR_NETWORK") {
        
        setError("Server is unavailable. Check that the API is running on port 5000 (dotnet run).");

      } else if (err.response?.data?.error) {
        setError(err.response.data.error);
      } else {
        setError("Unexpected error. Please try again.");
      }
    } finally {

      setIsLoading(false)
    }
  };

  const handleReset = () => {
    setResult(null);
    setError(null);
    setIsLoading(false);
  };
   return (
    <div className="app">
 
      {/* ——— HEADER ——— */}
      <header className="header">
        <div className="logo-wrap">
          <div className="logo-icon">🌍</div>
          <span className="logo-name">EcoLens</span>
        </div>
        <p className="header-sub">
          Prends en photo n'importe quel objet et découvre son impact
          environnemental — avec des conseils adaptés à ton contexte réel.
        </p>
        {/* Badge qui explique l'angle unique de l'app */}
        <span className="header-badge">
          🇭🇹 Adapté aux environnements à ressources limitées
        </span>
      </header>
 
      {/* ——— CONTENU PRINCIPAL ——— */}
      <main>
 
        {/* Affichage conditionnel selon l'état */}
 
        {/* CAS 1 : pas de résultat → zone d'upload */}
        {!result && (
          <ImageUploader onAnalyze={handleAnalyze} isLoading={isLoading} />
        )}
 
        {/* CAS 2 : chargement → spinner */}
        {isLoading && (
          <div className="loading-box">
            <div className="spinner" />
            <p className="loading-title">Analyse de l'impact en cours...</p>
            <p className="loading-sub">Calcul de l'impact carbone en cours 🌿</p>
          </div>
        )}
 
        {/* CAS 3 : erreur → message d'erreur */}
        {error && !isLoading && (
          <div className="error-box">
            <span style={{ fontSize: 18 }}>⚠️</span>
            <div>
              <strong>Erreur : </strong>{error}
              <button className="btn-retry" onClick={handleReset}>
                ↩ Réessayer
              </button>
            </div>
          </div>
        )}
 
        {/* CAS 4 : résultat reçu → carte de résultat */}
        {result && !isLoading && (
          <ResultCard result={result} onReset={handleReset} />
        )}
 
      </main>
 
      {/* ——— FOOTER ——— */}
      <footer className="page-footer">
        <p>
          Propulsé par{" "}
         <a href="https://openrouter.ai" target="_blank" rel="noreferrer">
  OpenRouter + Google Gemma
</a>
          {" "}&amp;{" "}
          <a href="https://dotnet.microsoft.com" target="_blank" rel="noreferrer">
            ASP.NET Core
          </a>
        </p>
        <p>🌱 DEV Weekend Challenge — Earth Day 2026</p>
      </footer>
 
    </div>
  );
}