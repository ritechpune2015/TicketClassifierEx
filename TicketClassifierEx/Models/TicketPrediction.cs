using Microsoft.ML.Data;

namespace TicketClassifierEx.Models
{
    public class TicketPrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedCategory { get; set; }
    }
}
