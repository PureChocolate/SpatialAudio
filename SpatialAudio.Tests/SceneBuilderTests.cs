using SpatialAudio.Visualizer.Core;
using SpatialAudio.Telemetry;
namespace SpatialAudio.Tests
{
    public class SceneBuilderTests
    {
        private static TelemetryFrame AllBands(float left, float right)
        {
            var frame = new TelemetryFrame();
            for (int b = 0; b < SpectrumBands.Count; b++)
            {
                frame.SpectrumL[b] = left;
                frame.SpectrumR[b] = right;
            }

            return frame;
        }

        private static int ArgMax(Span<BarInstance> bars, int start, int count)
        {
            int best = start;
            for (int i = start + 1; i < start + count; i++)
            {
                if (bars[i].Length > bars[best].Length) best = i;
            }

            return best;
        }

        [Fact]
        public void SilenceLength()
        {
            BarInstance[] bars = new BarInstance[SpectrumBands.Count * 2];
            SceneBuilder.Build(new TelemetryFrame(), bars);

            Assert.Equal(SceneBuilder.BarCount, bars.Length);
            Assert.All(bars, b => Assert.True(MathF.Abs(b.Length - 0.02f) < 1e-6f));
        }

        [Fact]
        public void FullScaleLength()
        {
            BarInstance[] bars = new BarInstance[SceneBuilder.BarCount];
            SceneBuilder.Build(AllBands(1f, 1f), bars);

            Assert.All(bars, b => Assert.True(MathF.Abs(b.Length - 1f) < 1e-5f));
        }

        [Fact]
        public void EarHalvesAndAngles()
        {
            BarInstance[] bars = new BarInstance[SceneBuilder.BarCount];
            SceneBuilder.Build(AllBands(1f, 1f), bars);

            for (int b = 0; b < SpectrumBands.Count; b++)
            {
                BarInstance left = bars[b];
                BarInstance right = bars[SpectrumBands.Count + b];

                Assert.Equal(0f, left.Ear);
                Assert.Equal(1f, right.Ear);

                float expectedLeft = 1.5f * MathF.PI - (b + 0.5f) / SpectrumBands.Count * MathF.PI;
                float expectedRight = -0.5f * MathF.PI + (b + 0.5f) / SpectrumBands.Count * MathF.PI;

                Assert.True(MathF.Abs(left.AngleRad - expectedLeft) < 1e-5f);
                Assert.True(MathF.Abs(right.AngleRad - expectedRight) < 1e-5f);
                Assert.True(MathF.Abs(left.AngleRad + right.AngleRad - MathF.PI) < 1e-5f);

                if (b > 0)
                {
                    Assert.True(left.AngleRad < bars[b - 1].AngleRad);
                    Assert.True(right.AngleRad > bars[SpectrumBands.Count + b - 1].AngleRad);
                }
            }
        }

        [Fact]
        public void SingleBandPeaks()
        {
            var frame = new TelemetryFrame();
            frame.SpectrumL[10] = 1f;
            frame.SpectrumR[20] = 1f;

            BarInstance[] bars = new BarInstance[SceneBuilder.BarCount];
            SceneBuilder.Build(frame, bars);

            Assert.Equal(10, ArgMax(bars, 0, SpectrumBands.Count));
            Assert.Equal(SpectrumBands.Count + 20, ArgMax(bars, SpectrumBands.Count, SpectrumBands.Count));

            for (int i = 0; i < bars.Length; i++)
            {
                float expected = (i == 10 || i == SpectrumBands.Count + 20) ? 1f : 0.02f;
                Assert.True(MathF.Abs(bars[i].Length - expected) < 1e-5f, $"bar {i}: {bars[i].Length}");
            }
        }
    }
}
