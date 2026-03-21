using System.IO;
using System.Threading;

namespace WebsiteBlockerUltimate
{
    public class WatchdogService
    {
        FileSystemWatcher watcher;
        AppData data;

        public WatchdogService(AppData d)
        {
            data = d;
        }

        public void Start()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                @"drivers\etc");

            watcher = new FileSystemWatcher(dir, "hosts");
            watcher.Changed += (s, e) =>
            {
                Thread.Sleep(500);
                HostsManager.Apply(data.BlockedSites);
            };

            watcher.EnableRaisingEvents = true;
        }
    }
}
