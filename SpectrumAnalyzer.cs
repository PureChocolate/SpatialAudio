using SpatialAudio.Telemetry;
namespace SpatialAudio
{
    internal sealed class SpectrumAnalyzer
    {
        public int SampleRate { get; }
        public float[] BandsL { get; }
        public float[] BandsR { get; }

        private readonly float[] _histL;
        private readonly float[] _histR;
        private int _histPos;
        private readonly float[] _window;
        private readonly float[] _re;
        private readonly float[] _im;
        private readonly int[] _loBin;
        private readonly int[] _hiBin;

        private const int FFTSize = 1024;

        public SpectrumAnalyzer(int sampleRate)
        {
            SampleRate = sampleRate;
            BandsL = new float[SpectrumBands.Count];
            BandsR = new float[SpectrumBands.Count];
            _histL = new float[FFTSize];
            _histR = new float[FFTSize];
            _re = new float[FFTSize];
            _im = new float[FFTSize];
            _window = new float[FFTSize];
            for(int i = 0; i < FFTSize; i++)
            {
                _window[i] = 0.5f - 0.5f *(MathF.Cos((MathF.PI * 2f * i) / FFTSize));
            }

            _loBin = new int[SpectrumBands.Count];
            _hiBin = new int[SpectrumBands.Count];
            for (int b = 0; b < SpectrumBands.Count; b++)
            {
                int lo = (int)Math.Ceiling(SpectrumBands.LowHz(b) * 1024 / SampleRate);
                int hi= (int)Math.Ceiling(SpectrumBands.HighHz(b) * 1024 / SampleRate) - 1;

                if(hi < lo)
                {
                    float mid = (SpectrumBands.LowHz(b) + SpectrumBands.HighHz(b)) * 0.5f;
                    lo = hi = (int)MathF.Round(mid * FFTSize / SampleRate);
                }

                _loBin[b] = Math.Clamp(lo,1,FFTSize / 2 - 1);
                _hiBin[b] = Math.Clamp(hi, 1, FFTSize / 2 - 1);
            }


        }

        public void Push(float[] interleaved, int frames)
        {
            int start = Math.Max(0, frames - 1024);
            for (int frame = start; frame < frames; frame++)
            {
                _histL[_histPos] = interleaved[2 * frame];
                _histR[_histPos] = interleaved[2 * frame + 1];

                _histPos = (_histPos + 1) & 1023;
            }
        }
        private void AnalyzeChannel(float[] hist, float[] bands)
        {
            Array.Clear(_im, 0, _im.Length);

            for(int i = 0; i < FFTSize; i++)
            {
                int idx = (_histPos + i) & (FFTSize - 1);
                _re[i] = hist[idx] * _window[i];
            }

            Spatializer.FFTProcessIter(_re, _im);

            for (int b = 0; b < SpectrumBands.Count; b++) {
                float peak = 0f;
                for(int k = _loBin[b]; k <= _hiBin[b]; k++)
                {
                    float amp = 4f * MathF.Sqrt(_re[k] * _re[k] + _im[k] * _im[k]) / FFTSize;
                    if (amp > peak) peak = amp;
                }
                bands[b] = peak;
            }
        }

        public void Analyze()
        {
            AnalyzeChannel(_histL, BandsL);
            AnalyzeChannel(_histR, BandsR);
        }
    }
}
