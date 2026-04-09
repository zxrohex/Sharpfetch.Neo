using Hardware.Info;
using Sharpfetch.Neo.Common.Helpers.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sharpfetch.Neo.Core.SystemInfo
{
    public class WindowsSystemInfo : ISystemInfo
    {
        HardwareInfo _hwInfo;

        public WindowsSystemInfo()
        {
            _hwInfo = new HardwareInfo();

            _hwInfo.RefreshAll();
        }

        public string Username => Environment.UserName;

        public string MachineName => Environment.MachineName;

        public string Header => $"{Username}@{MachineName}";

        public string OSName => Environment.OSVersion.GetOSName();

        public string OSDescription => Environment.OSVersion.GetOSName() + " " + Environment.OSVersion.VersionString;

        public string OSVersion => Environment.OSVersion.VersionString;

        public string ComputerModel => _hwInfo.ComputerSystemList.FirstOrDefault().Description;

        public string Kernel => "WinNT (ntoskrnl.exe)";

        public TimeSpan Uptime => TimeSpan.FromTicks(Environment.TickCount64);

        public List<string> Resolutions => _hwInfo.VideoControllerList.Select(v => v.CurrentHorizontalResolution + "x" + v.CurrentVerticalResolution + "@" + v.CurrentRefreshRate + "Hz").ToList();

        public string Shell => throw new NotImplementedException();

        public string Terminal => throw new NotImplementedException();

        public string CPUName => _hwInfo.CpuList.FirstOrDefault().Name;

        public string CPUDescription => _hwInfo.CpuList.FirstOrDefault().Description;

        public List<string> GPUDescriptions => _hwInfo.VideoControllerList.DistinctBy(v => v.Description).Select(v => v.Description).ToList();

        public int MemorySize => (int)(_hwInfo.MemoryStatus.TotalPhysical / (1024 * 1024));

        public int MemoryUsed => (int)((_hwInfo.MemoryStatus.TotalPhysical - _hwInfo.MemoryStatus.AvailablePhysical) / (1024 * 1024));

        public string Output()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(Header);
            sb.AppendLine(new string('-', Header.Length));
            sb.AppendLine($"OS: {OSDescription} {OSVersion}");
            sb.AppendLine($"Model: {ComputerModel}");
            sb.AppendLine($"Kernel: {Kernel}");
            sb.AppendLine($"Uptime: {Uptime:dd\\.hh\\:mm\\:ss}");
            sb.AppendLine($"Resolution: {string.Join(", ", Resolutions)}");
            sb.AppendLine($"Shell: {Shell}");
            sb.AppendLine($"Terminal: {Terminal}");
            sb.AppendLine($"CPU: {CPUDescription}");
            sb.AppendLine($"GPU: {string.Join(", ", GPUDescriptions)}");
            sb.AppendLine($"Memory Size: {MemoryUsed} MB / {MemorySize} MB");

            return sb.ToString();
        }

        private string GetShell()
        {

        }

        private string GetTerminal()
        {

        }
    }
}
