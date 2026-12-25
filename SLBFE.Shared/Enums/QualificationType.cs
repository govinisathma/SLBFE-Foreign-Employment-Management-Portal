using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SLBFE.Shared.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum QualificationType
    {
        Education = 0,
        Professional = 1,
        Experience = 2
    }
}
