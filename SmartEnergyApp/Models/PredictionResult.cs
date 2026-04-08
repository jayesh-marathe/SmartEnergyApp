using Microsoft.ML.Data;

namespace SmartEnergyApp.Models
{
    public class PredictionResult
    {
        [ColumnName("Score")]
        public float PredictedEnergy { get; set; }
    }
}
