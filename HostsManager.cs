using System.Diagnostics;
using System.IO;
using System.Text;

namespace WebsiteBlockerUltimate
{
    public static class HostsManager
    {
        static string path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.System),
            @"drivers\etc\hosts");

        static string backup = path + ".bak";

        public static void Apply(List<string> domains)
        {
            if (!File.Exists(backup))
                File.Copy(path, backup, true);

            var lines = File.ReadAllLines(path).ToList();
            lines.RemoveAll(l => l.Contains("#WBU"));

            foreach (var d in domains)
                lines.Add($"0.0.0.0 {d} #WBU");

            File.WriteAllLines(path, lines, Encoding.UTF8);
            Flush();
        }

        public static void Restore()
        {
            if (File.Exists(backup))
                File.Copy(backup, path, true);
            Flush();
        }

        static void Flush()
        {
            Process.Start("ipconfig", "/flushdns");
        }
    }
}
