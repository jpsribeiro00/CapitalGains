using System.Text.Json.Serialization;

namespace CapitalGains.Models
{
    public class TaxResult
    {
        [JsonPropertyName("tax")]
        public decimal Tax { get; private set; }

        public TaxResult(decimal tax)
        {
            Tax = Math.Round(tax, 2);
        }
    }
}
