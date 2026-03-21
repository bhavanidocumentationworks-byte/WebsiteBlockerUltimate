using System.Collections.Generic;

namespace WebsiteBlockerUltimate
{
    public class AppData
    {
        public List<string> BlockedSites { get; set; } = new();
        public string PasswordHash { get; set; } = "";
        public bool StrictMode { get; set; } = false;
    }
}
