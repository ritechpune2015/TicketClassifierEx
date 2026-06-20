using Microsoft.ML;
using TicketClassifierEx.Models;

namespace TicketClassifierEx.Services
{
    public class TicketClassificationService
    {
        private readonly PredictionEngine
    <TicketData,
     TicketPrediction> _predictionEngine;
      public TicketClassificationService()
        {
            var mlContext = new MLContext();
            IDataView data=mlContext.Data.LoadFromTextFile<TicketData>("Data/ticketdata.csv", hasHeader: true, separatorChar: ',');

            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label", nameof(TicketData.Category)).Append(mlContext.Transforms.Text.FeaturizeText("Features", nameof(TicketData.Text))).Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy()).Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var model = pipeline.Fit(data);


            _predictionEngine =mlContext.Model
                .CreatePredictionEngine
                <TicketData,
                 TicketPrediction>(model);
        }

        public string Predict(string text)
        {
            var prediction =
                _predictionEngine.Predict(
                    new TicketData
                    {
                        Text = text
                    });

            return prediction.PredictedCategory;
        }

    }
}
