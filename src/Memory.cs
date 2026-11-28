using System.Diagnostics;

namespace EldenRingTrainer.Trainer;

internal static class Memory
{
    internal static bool Find() => Process.GetProcessesByName("elden").Length > 0;
}
