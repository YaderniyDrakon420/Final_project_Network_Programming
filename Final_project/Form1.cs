using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Text.Json;

namespace Client
{
    public partial class Form1 : Form
    {
        List<FootballTeam> teams = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "teams.json");
                if (!File.Exists(jsonPath))
                {
                    MessageBox.Show("Файл teams.json не знайдено!");
                    return;
                }

                string jsonText = File.ReadAllText(jsonPath);
                teams = JsonSerializer.Deserialize<List<FootballTeam>>(jsonText);

                listTeams.DataSource = teams;
                listTeams.DisplayMember = "Name";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні команд: " + ex.Message);
            }
        }

        private void listTeams_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listTeams.SelectedItem is FootballTeam team)
            {
                lblCountry.Text = $"Країна: {team.Country}";
                listPlayers.DataSource = team.Players;

                string logoFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, team.LogoPath);
                if (File.Exists(logoFile))
                    pictureLogo.Image = System.Drawing.Image.FromFile(logoFile);
                else
                    pictureLogo.Image = null;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string player = txtPlayer.Text.Trim();
            if (string.IsNullOrEmpty(player))
                return;

            FootballTeam foundTeam = null;
            foreach (var team in teams)
            {
                foreach (var p in team.Players)
                {
                    if (p.Equals(player, StringComparison.OrdinalIgnoreCase))
                    {
                        foundTeam = team;
                        break;
                    }
                }
                if (foundTeam != null) break;
            }

            if (foundTeam != null)
                lblResult.Text = $"Гравець {player} грає у {foundTeam.Name}";
            else
                lblResult.Text = $"Команду для {player} не знайдено";
        }
    }
}
