using SpatialAudio.Telemetry;
using SpatialAudio.Visualizer.Core;

namespace SpatialAudio.Visualizer.Core
{
    public readonly struct BarInstance
    {
        public readonly float AngleRad;
        public readonly float Length;
        public readonly float Ear;

        public BarInstance(float angleRad, float length, float ear)
        {
            AngleRad = angleRad;
            Length = length;
            Ear = ear;
        }
    }
    public static class SceneBuilder
    {
        public const int Bands = SpectrumBands.Count;
        public const int BarCount = Bands * 2;
        public const float MinLength = 0.02f;
        public const float MinDb = -60f;
        public const float MaxDb = 0f;

        public static void Build(TelemetryFrame frame, Span<BarInstance> dest)
        {
            for(int b = 0; b < Bands; b++)
            {
                float left = Height(frame.SpectrumL[b]);
                float right = Height(frame.SpectrumR[b]);

                dest[b] = new BarInstance(
                    1.5f * MathF.PI - (b + 0.5f) / Bands * MathF.PI, left, 0f);
                dest[Bands + b] = new BarInstance(
                    -0.5f * MathF.PI + (b + 0.5f) / Bands * MathF.PI, right, 1f);
            }
        }

        private static float Height(float amplitude)
        {
            float db = SpectrumMapping.ToDb(amplitude, 1f);
            float t = Math.Clamp((db - MinDb) / (MaxDb - MinDb), 0f, 1f);
            return MinLength + (1f - MinLength) * t;
        }
    }
}
