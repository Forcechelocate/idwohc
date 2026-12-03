// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using System.Text.Json.Serialization;

namespace Toobit.Net.Objects.Sockets
{
    internal record PingResponse
    {
        [JsonPropertyName("pong")]
        public long Pong { get; set; }
    }
}
