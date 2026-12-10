using SpatialAudio.Telemetry;
using System.Diagnostics;

namespace SpatialAudio.Visualizer
{
    internal sealed class SyntheticFrameSource : IFrameSource
    {
        private readonly TelemetryFrame _frame = new();
        private readonly Stopwatch _clock = Stopwatch.StartNew();

        public TelemetryFrame? Latest
        {
            get
            {
                float t = (float)_clock.Elapsed.TotalSeconds;
                Build(t);
                return _frame;
            }
        }

        private void Build(float t)
        {
            _frame.Sequence++;
            _frame.AzimuthDeg = (t * 40f) % 360f;
            _frame.DistancePx = 500f;
            _frame.WindowTitle = "synthetic";
            _frame.LevelL = 1f;
            _frame.LevelR = 1f;

            float centerL = 20f + 18f * MathF.Sin(t * 0.9f);
            float centerR = 75f + 18f * MathF.Sin(t * 0.9f + 1.7f);

            for(int b = 0; b < SpectrumBands.Count; b++)
            {
                float dL = (b - centerL) / 7f;
                float dR = (b - centerR) / 7f;
                _frame.SpectrumL[b] = MathF.Exp(-0.5f * dL * dL);
                _frame.SpectrumR[b] = MathF.Exp(-0.5f * dR * dR);
            }
        }

        public void Dispose() { }
    }
}
