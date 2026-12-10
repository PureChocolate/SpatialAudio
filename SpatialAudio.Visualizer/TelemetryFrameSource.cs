using SpatialAudio.Telemetry;

namespace SpatialAudio.Visualizer
{
    internal sealed class TelemetryFrameSource : IFrameSource
    {
        private readonly string _pipeName;
        private readonly Thread _thread;
        private readonly ManualResetEventSlim _stop = new(false);
        private readonly object _clientLock = new();

        private TelemetryClient? _client;
        private TelemetryFrame? _latest;
        private volatile bool _running = true;
        public TelemetryFrameSource(string pipeName = TelemetryProtocol.DefaultPipeName)
        {
            _pipeName = pipeName;
            _thread = new Thread(Run) { IsBackground = true, Name = "TelemetryFrameSource"};
            _thread.Start();
        }

        public TelemetryFrame? Latest => Volatile.Read(ref _latest);

        public void Run()
        {
            while (_running)
            {
                TelemetryClient client = new TelemetryClient(_pipeName);
                try
                {
                    if (!client.Connect(1000))
                    {
                        client.Dispose();
                        _stop.Wait(1000);
                        continue;
                    }

                    lock (_clientLock) _client = client;
                    if (!_running) break;

                    while (_running)
                    {
                        TelemetryFrame? frame = client.ReadFrame();
                        if (frame is null) break;
                        Volatile.Write(ref _latest, frame);
                    }
                } catch(Exception ex) when (ex is IOException or InvalidDataException or ObjectDisposedException or UnauthorizedAccessException)
                {
                    //
                }
                finally
                {
                    lock (_clientLock)
                    {
                        if (ReferenceEquals(_client, client)) _client = null;
                    }
                    client.Dispose();
                }

                _stop.Wait(1000);
            }
        }

        public void Dispose()
        {
            _running = false;
            _stop.Set();

            lock(_clientLock) _client?.Dispose();

            if (_thread.IsAlive) _thread.Join(2000);
            _stop.Dispose();
        }
    }
}
