using System.Text.Json;

namespace WebsiteBlockerUltimate
{
    public partial class MainForm : Form
    {
        AppData data;
        string file = "AppData.json";

        public MainForm()
        {
            InitializeComponent();
            LoadData();
            RefreshList();
        }

        void LoadData()
        {
            if (File.Exists(file))
                data = JsonSerializer.Deserialize<AppData>(File.ReadAllText(file));
            else
                data = new AppData();
        }

        void Save()
        {
            File.WriteAllText(file, JsonSerializer.Serialize(data));
        }

        void RefreshList()
        {
            listBox1.Items.Clear();
            foreach (var s in data.BlockedSites)
                listBox1.Items.Add(s);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var s = txtSite.Text.Replace("https://","").Replace("http://","");
            if (!data.BlockedSites.Contains(s))
            {
                data.BlockedSites.Add(s);
                Save();
                RefreshList();
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            HostsManager.Apply(data.BlockedSites);
            MessageBox.Show("Blocking Applied");
        }
    }
}
