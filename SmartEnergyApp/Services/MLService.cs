using Microsoft.ML;
using SmartEnergyApp.Models;

namespace SmartEnergyApp.Services
{
    public class MLService
    {
        private readonly MLContext mlContext;
        private ITransformer model;
        private PredictionEngine<EnergyData, PredictionResult> predictor;

        public MLService()
        {
            mlContext = new MLContext();
        }

        public void Train(string filePath)
        {
            var data = mlContext.Data.LoadFromTextFile<EnergyData>(
                filePath,
                hasHeader: true,
                separatorChar: ',' 
            );

       
            var splitData = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

            var pipeline =
            
                mlContext.Transforms.CopyColumns("Label", "EnergyConsumption")

                .Append(mlContext.Transforms.Concatenate("Features",
                    nameof(EnergyData.Temperature),
                    nameof(EnergyData.Hour),
                    nameof(EnergyData.DayOfWeek),
                    nameof(EnergyData.Appliances)))

                .Append(mlContext.Transforms.NormalizeMinMax("Features"))

                .Append(mlContext.Regression.Trainers.LightGbm());

            model = pipeline.Fit(splitData.TrainSet);

            predictor = mlContext.Model.CreatePredictionEngine<EnergyData, PredictionResult>(model);
        }

        public float Predict(float temp, float hour, float appliances)
        {
            if (predictor == null)
                throw new Exception("Model is not trained yet!");

            var input = new EnergyData
            {
                Temperature = temp,
                Hour = hour,
                DayOfWeek = 1, 
                Appliances = appliances
            };

            var result = predictor.Predict(input);

            return (float)Math.Round(result.PredictedEnergy, 2);
        }
    }
}

