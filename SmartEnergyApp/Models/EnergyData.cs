using Microsoft.ML.Data;

namespace SmartEnergyApp.Models
{
    public class EnergyData
    {
        [LoadColumn(0)] public float Temperature { get; set; }
        [LoadColumn(1)] public float Hour { get; set; }
        [LoadColumn(2)] public float DayOfWeek { get; set; }
        [LoadColumn(3)] public float Appliances { get; set; }

        [LoadColumn(4)]
        public float EnergyConsumption { get; set; }
    }
}
