import { useState, useRef } from "react";

export default function ImageUploader({ onAnalyze, isLoading }) {
  const [file, setFile] = useState(null);
  const [preview, setPreview] = useState(null);
  const [isDragging, setDrag] = useState(false);

  const inputRef = useRef(null);

  const handleFile = (f) => {
    if (!f) return;

    if (!f.type.startsWith("image/")) {
      alert("Invalid file. Please select a JPG, PNG, or WebP image.");
      return;
    }

    if (f.size > 10 * 1024 * 1024) {
      alert("Image is too large. Maximum size: 10 MB.");
      return;
    }

    setFile(f);

    setPreview(URL.createObjectURL(f));
  };

  const onInputChange = (e) => handleFile(e.target.files[0]);

  const onDrop = (e) => {
    e.preventDefault();
    setDrag(false);
    handleFile(e.dataTransfer.files[0]);
  };

  const reset = () => {
    setFile(null);
    if (preview) URL.revokeObjectURL(preview);
    setPreview(null);
    if (inputRef.current) inputRef.current.value = "";
  };


  const fmtSize = (b) => {
    if (b < 1024) return b + " B";
    if (b < 1048576) return (b /1024).toFixed(1) + " KB";
    return (b / 1048576).toFixed(1) + " MB";
  };


  if (file && preview) {
    return (
      <div>
        {/* Preview de l'image avec informations */}
        <div className="preview-box">
          <img src={preview} alt="Aperçu" className="preview-img" />
          <div className="preview-meta">
            <p className="preview-name">{file.name}</p>
            <p className="preview-size">{fmtSize(file.size)}</p>
            <button className="btn-change" onClick={reset} disabled={isLoading}>
              ✕ Changer l'image
            </button>
          </div>
        </div>
 
        {/* Bouton principal qui déclenche l'analyse */}
        <button
          className="btn-analyze"
          onClick={() => onAnalyze(file)}
          disabled={isLoading}
        >
          {isLoading ? "⏳ Analyse en cours..." : "🔍 Analyser l'impact environnemental"}
        </button>
      </div>
    );
  }
 
  // ——— ÉTAT 1 : aucune image ———
  return (
    <div>
      <div
        className={`upload-zone ${isDragging ? "drag-over" : ""}`}
        onDrop={onDrop}
        onDragOver={(e) => { e.preventDefault(); setDrag(true); }}
        onDragLeave={() => setDrag(false)}
        onClick={() => inputRef.current?.click()}
      >
        <span className="upload-icon">📷</span>
        <p className="upload-title">Dépose une photo ici</p>
        <p className="upload-hint">
          Repas, produit, véhicule, électronique, vêtement...
          <br />
          JPG · PNG · WebP — max 10 MB
        </p>
        <button className="btn-upload" type="button">Choisir une image</button>
      </div>
 
      {/* Input file caché — déclenché par le clic sur la zone */}
      <input
        ref={inputRef}
        type="file"
        accept="image/jpeg,image/png,image/webp"
        style={{ display: "none" }}
        onChange={onInputChange}
      />
    </div>
  );
  }