namespace Client
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.ListBox listTeams;
        private System.Windows.Forms.ListBox listPlayers;
        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtPlayer;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSearch;

        private void InitializeComponent()
        {
            this.panelLeft = new System.Windows.Forms.Panel();
            this.listTeams = new System.Windows.Forms.ListBox();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblCountry = new System.Windows.Forms.Label();
            this.pictureLogo = new System.Windows.Forms.PictureBox();
            this.listPlayers = new System.Windows.Forms.ListBox();
            this.txtPlayer = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // panelLeft
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Width = 250;
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.panelLeft.Controls.Add(this.listTeams);

            // listTeams
            this.listTeams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listTeams.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.listTeams.ForeColor = System.Drawing.Color.White;
            this.listTeams.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.listTeams.SelectedIndexChanged += new System.EventHandler(this.listTeams_SelectedIndexChanged);

            // panelRight
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelRight.Padding = new System.Windows.Forms.Padding(20);
            this.panelRight.Controls.Add(this.lblCountry);
            this.panelRight.Controls.Add(this.pictureLogo);
            this.panelRight.Controls.Add(this.listPlayers);
            this.panelRight.Controls.Add(this.txtPlayer);
            this.panelRight.Controls.Add(this.btnLoad);
            this.panelRight.Controls.Add(this.btnSearch);
            this.panelRight.Controls.Add(this.lblResult);

            // lblCountry
            this.lblCountry.Location = new System.Drawing.Point(20, 20);
            this.lblCountry.Size = new System.Drawing.Size(400, 40);
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);

            // pictureLogo
            this.pictureLogo.Location = new System.Drawing.Point(20, 70);
            this.pictureLogo.Size = new System.Drawing.Size(250, 250);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // listPlayers
            this.listPlayers.Location = new System.Drawing.Point(300, 70);
            this.listPlayers.Size = new System.Drawing.Size(350, 250);
            this.listPlayers.Font = new System.Drawing.Font("Segoe UI", 12F);

            // txtPlayer
            this.txtPlayer.Location = new System.Drawing.Point(20, 340);
            this.txtPlayer.Size = new System.Drawing.Size(200, 30);
            this.txtPlayer.Font = new System.Drawing.Font("Segoe UI", 12F);

            // btnLoad
            this.btnLoad.Text = "Завантажити команди";
            this.btnLoad.Location = new System.Drawing.Point(240, 340);
            this.btnLoad.Size = new System.Drawing.Size(180, 35);
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            // btnSearch
            this.btnSearch.Text = "Пошук гравця";
            this.btnSearch.Location = new System.Drawing.Point(440, 340);
            this.btnSearch.Size = new System.Drawing.Size(150, 35);
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // lblResult
            this.lblResult.Location = new System.Drawing.Point(20, 390);
            this.lblResult.Size = new System.Drawing.Size(630, 30);
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic);
            this.lblResult.ForeColor = System.Drawing.Color.DarkRed;

            // Form1
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Text = "Football Client";
            this.BackColor = System.Drawing.Color.White;

            this.ResumeLayout(false);
        }
    }
}
