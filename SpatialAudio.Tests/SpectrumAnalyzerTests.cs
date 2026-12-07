using SpatialAudio.Telemetry;
namespace SpatialAudio.Tests
{
    public class SpectrumAnalyzerTests
    {
        private static float[] SineFrames(float hz, int sampleRate, int frames, float amplitude)
        {
            float[] interleaved = new float[frames * 2];
            for (int i = 0; i < frames; i++)
            {
                interleaved[2 * i] = amplitude * MathF.Sin(2f * MathF.PI * hz * i / sampleRate);
            }

            return interleaved;
        }

        private static int BandContaining(float hz)
        {
            for(int b = 0; b < SpectrumBands.Count; b++)
            {
                if(hz >= SpectrumBands.LowHz(b) && hz < SpectrumBands.HighHz(b))
                {
                    return b;
                }
            }
            throw new ArgumentOutOfRangeException(nameof(hz));
        }

        private static int ArgMax(float[] values)
        {
            int best = 0;
            for(int i = 0; i < values.Length; i++)
            {
                if (values[i] > values[best]) best = i;
            }
            return best;
        }

        [Fact]
        public void Sine_LandsInExpectedBand_OnLeft()
        {
            const int sampleRate = 48000;
            const int frames = 1024;
            const float hz = 937.5f;
            var analyzer = new SpectrumAnalyzer(sampleRate);

            analyzer.Push(SineFrames(hz, sampleRate, frames, 1f), frames);
            analyzer.Analyze();

            int expected = BandContaining(hz);
            Assert.Equal(expected, ArgMax(analyzer.BandsL));
            Assert.True(analyzer.BandsL[expected] > 0.9f, $"Peak was {analyzer.BandsL[expected]}");
            Assert.All(analyzer.BandsR, v => Assert.True(v < 1e-4f));
        }

        [Fact]
        public void Silence_IsSilent()
        {
            var analyzer = new SpectrumAnalyzer(48000);
            
            analyzer.Push(new float[2048], 1024);
            analyzer.Analyze();

            Assert.All(analyzer.BandsL, v => Assert.True(v < 1e-6f));
            Assert.All(analyzer.BandsR, v => Assert.True(v < 1e-6f));
        }

        [Fact]
        public void Push_KeepOnlyLast1024Frames()
        {
            const int sampleRate = 48000;
            const float hz = 937.5f;
            var analyzer = new SpectrumAnalyzer(sampleRate);

            float[] interleaved = new float[2048 * 2];
            for (int i = 0; i < 1024; i++)
            {
                interleaved[2 * i] = MathF.Sin(2f * MathF.PI * hz * i / sampleRate);
            }
            analyzer.Push(interleaved, 2048);
            analyzer.Analyze();

            Assert.All(analyzer.BandsL, v => Assert.True(v < 1e-4f, $"band was {v}"));
        }

        [Fact]
        public void Push_ZerosFirst1024Frames()
        {
            const int sampleRate = 48000;
            const float hz = 937.5f;
            var analyzer = new SpectrumAnalyzer(sampleRate);

            float[] interleaved = new float[2048 * 2];
            for(int i = 1024; i < 2048; i++)
            {
                interleaved[(2 * i)] = MathF.Sin(2f * MathF.PI * hz * i / sampleRate);
            }

            analyzer.Push(interleaved, 2048);
            analyzer.Analyze();

            int expected = BandContaining(hz);
            Assert.Equal(expected, ArgMax(analyzer.BandsL));
            Assert.True(analyzer.BandsL[expected] > 0.9f, $"peak was {analyzer.BandsL[expected]}");
        }
    }
}
