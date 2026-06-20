using Microsoft.ML.Data;

namespace TicketClassifierEx.Models
{
    public class TicketData
    {
        [LoadColumn(0)]
        public string Text { get; set; }

        [LoadColumn(1)]
        public string Category { get; set; }
    }
}
