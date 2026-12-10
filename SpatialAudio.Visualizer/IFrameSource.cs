using SpatialAudio.Telemetry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpatialAudio.Visualizer
{
    internal interface IFrameSource : IDisposable
    {
        TelemetryFrame? Latest { get; }
    }
}
