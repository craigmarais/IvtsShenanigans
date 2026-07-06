using System.Threading.Tasks.Sources;

namespace IvtsShenanigans.Ivts
{
    internal class Recipient : IValueTaskSource<Signal>
    {
        private ManualResetValueTaskSourceCore<Signal> _signal = new()
        {
            RunContinuationsAsynchronously = false,
        };

        public ValueTask<Signal> WaitAsync()
        {
            return new ValueTask<Signal>(this, _signal.Version);
        }

        internal void Reset()
        {
            _signal.Reset();
        }

        public void Complete(Signal signal)
        {
            _signal.SetResult(signal);
        }

        public Signal GetResult(short token)
        {
            return _signal.GetResult(_signal.Version);
        }

        public ValueTaskSourceStatus GetStatus(short token)
        {
            return _signal.GetStatus(_signal.Version);
        }

        public void OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags)
        {
            _signal.OnCompleted(continuation, state, _signal.Version, flags);
        }

    }
}
