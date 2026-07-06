using IvtsShenanigans;
using IvtsShenanigans.Ivts;

internal class Program
{
    static Recipient _recipient = new ();
    static Thread _offsiteThread;

    static CancellationTokenSource _cts = new();
    static int _taskNumber;

    static async void MainThreadProcess()
    {
        Console.WriteLine("Starting the process");
        while (true)
        {
            var signal = await _recipient.WaitAsync();
            Console.WriteLine($"Step {signal.TaskNumber} process complete, waiting for continuation");
            if (!signal.Success)
            {
                Console.WriteLine($"Step {signal.TaskNumber} failed at offsite processor.");
                return;
            }

            _recipient.Reset();
        }
    }

    static void OffsiteThreadProcess(object? obj)
    {
        Console.WriteLine("<Enter> to signal continuation.");
        Console.WriteLine("<BackSpace> to signal failure.");
        while(!_cts.IsCancellationRequested)
        {
            _taskNumber++;
            Console.WriteLine($"Offsite thread pending step {_taskNumber}. ");
            var key = Console.ReadKey();
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    _recipient.Complete(new Signal() { TaskNumber = _taskNumber, Success = true });
                    break;
                case ConsoleKey.Backspace:
                    _recipient.Complete(new Signal() { TaskNumber = _taskNumber, Success = false });
                    return;
            }
        }
    }

    static async Task Main(string[] args)
    {
        MainThreadProcess();
        Console.WriteLine("Main thread continues");

        _offsiteThread = new Thread(OffsiteThreadProcess);
        _offsiteThread.Start();

        Console.WriteLine();
        Console.CancelKeyPress += StopTests;
    }

    static void StopTests(object? sender, ConsoleCancelEventArgs e)
    {
        if (e.Cancel)
            _cts.Cancel();
    }
}