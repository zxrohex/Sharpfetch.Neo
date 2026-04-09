using System;
using System.Collections.Generic;
using System.Text;

namespace Sharpfetch.Neo.Common.Helpers.Extensions
{
    public static class OperatingSystemExtensions
    {
        public static string GetOSName(this OperatingSystem os)
        {
            // I didn't knew that there actually old values kept in the enum, I thought they were removed, but they are still there, thx GH Copilot 
            return os.Platform switch {
             /* PlatformID.Win32S => "Windows 3.1",
                PlatformID.Win32Windows => "Windows 95/98/ME",
             */
                PlatformID.Win32NT => "Windows",
             // PlatformID.WinCE => "Windows CE",
                PlatformID.Unix => "Unix/Unix-based",
                PlatformID.MacOSX => "macOS",
                PlatformID.Other => "Other",
                _ => "Unknown"
            };
        }
    }
}
