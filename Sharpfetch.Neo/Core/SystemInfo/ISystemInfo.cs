using System;
using System.Collections.Generic;
using System.Text;

namespace Sharpfetch.Neo.Core.SystemInfo
{
    public interface ISystemInfo
    {
        public string Username { get; }

        public string MachineName { get; }

        public string OSName { get; }

        public string OSDescription { get; }

        public string OSVersion { get; }

        public string ComputerModel { get; }

        public string Kernel { get; }

        public TimeSpan Uptime { get; }

        public List<string> Resolutions { get; }

        public string Shell { get; }

        public string Terminal { get; }

        public string CPUName { get; }

        public string CPUDescription { get; }

        public List<string> GPUDescriptions { get; }

        public int MemorySize { get; }

        public int MemoryUsed { get; }

        public string Output();
    }
}
