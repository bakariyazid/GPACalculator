using System.Text.Json.Serialization;

namespace CGPACalculator.Models.Enums
{
     [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Grade : byte
    {
        A = 1,
        AB,
        B,
        BC,
        C,
        CD,
        D,
        E,
        F,
    }
}