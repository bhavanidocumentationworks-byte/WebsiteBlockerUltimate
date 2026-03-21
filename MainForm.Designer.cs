namespace WebsiteBlockerUltimate
{
    partial class MainForm
    {
        private TextBox txtSite;
        private Button btnAdd;
        private Button btnApply;
        private ListBox listBox1;

        private void InitializeComponent()
        {
            txtSite = new TextBox();
            btnAdd = new Button();
            btnApply = new Button();
            listBox1 = new ListBox();

            txtSite.SetBounds(20,20,200,30);

            btnAdd.Text="Add";
            btnAdd.SetBounds(230,20,80,30);
            btnAdd.Click+=btnAdd_Click;

            listBox1.SetBounds(20,60,290,200);

            btnApply.Text="Apply";
            btnApply.SetBounds(20,270,100,40);
            btnApply.Click+=btnApply_Click;

            Controls.AddRange(new Control[]{txtSite,btnAdd,listBox1,btnApply});
            Text="WebsiteBlockerUltimate";
            ClientSize=new System.Drawing.Size(340,330);
        }
    }
}
