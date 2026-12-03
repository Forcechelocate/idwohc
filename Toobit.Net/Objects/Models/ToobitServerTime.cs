// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿using System;
using System.Text.Json.Serialization;

namespace Toobit.Net.Objects.Models
{
    internal record ToobitServerTime
    {
        [JsonPropertyName("serverTime")]
        public DateTime Timestamp { get; set; }
    }
}
