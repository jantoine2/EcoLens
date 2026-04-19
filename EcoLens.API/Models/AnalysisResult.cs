namespace EcoLens.API.Models
{
    // =============================================
    // AnalysisResult - The main data model
    //==============================================

    public class AnalysisResult
    {
        // Name of the object detected by Gemini
        public string ObjectName { get; set; } = string.Empty;

        // Carbon Score 0 to 100
        // 0-25 = Low | 26-50 = Medium | 51-75 = high | 76-100 = very high
        public int CarbonScore { get; set; }

        // Level of impact in text
        public string ImpactLevel { get; set; } = string.Empty;

        // CO2 estimate
        public string Co2Estimate { get; set; } = string.Empty;

        public string ImpactEmoji { get; set; } = string.Empty;

        public string EcoAlternative { get; set; } = string.Empty;

        public List<string> Tips { get; set; } = new();
        
        public string LocalContext { get; set; } = string.Empty;
    }

}