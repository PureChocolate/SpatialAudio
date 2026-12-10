using SpatialAudio.Visualizer.Core;
using SpatialAudio.Telemetry;
namespace SpatialAudio.Tests
{
    public class SceneBuilderTests
    {
        [Fact]
        public void SilenceLength()
        {
            BarInstance[] bars = new BarInstance[SpectrumBands.Count * 2];
            SceneBuilder.Build(new TelemetryFrame(), bars);

            Assert.All(bars, b => Assert.Equal(SceneBuilder.MinLength, b.Length));
        }
    }
}
