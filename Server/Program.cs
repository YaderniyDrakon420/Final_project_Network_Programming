using System;
using System.Collections.Generic;

namespace Server
{
    internal class Program
    {
        static List<FootballTeam> teams = new List<FootballTeam>
        {
            new FootballTeam
            {
                Name = "Barcelona",
                Country = "Spain",
                Players = new string[]
                {
                    "Ter Stegen", "Piqué", "Alba", "Busquets", "De Jong",
                    "Pedri", "Gavi", "Ferran Torres", "Lewandowski", "Ansu Fati", "Raphinha"
                }
            },
            new FootballTeam
            {
                Name = "Manchester City",
                Country = "England",
                Players = new string[]
                {
                    "Ederson", "Walker", "Dias", "Stones", "Cancelo",
                    "Rodri", "De Bruyne", "Grealish", "Foden", "Haaland", "Mahrez"
                }
            },
            new FootballTeam
            {
                Name = "Real Madrid",
                Country = "Spain",
                Players = new string[]
                {
                    "Courtois", "Carvajal", "Alaba", "Militão", "Mendy",
                    "Modrić", "Kroos", "Casemiro", "Benzema", "Vinícius", "Rodrygo"
                }
            },
            new FootballTeam
            {
                Name = "Bayern Munich",
                Country = "Germany",
                Players = new string[]
                {
                    "Neuer", "Pavard", "Upamecano", "Süle", "Davies",
                    "Kimmich", "Goretzka", "Musiala", "Müller", "Sane", "Lewandowski"
                }
            },
            new FootballTeam
            {
                Name = "Liverpool",
                Country = "England",
                Players = new string[]
                {
                    "Alisson", "Alexander-Arnold", "Van Dijk", "Matip", "Robertson",
                    "Henderson", "Fabinho", "Thiago", "Salah", "Mane", "Firmino"
                }
            },
            new FootballTeam
            {
                Name = "Juventus",
                Country = "Italy",
                Players = new string[]
                {
                    "Szczęsny", "Cuadrado", "Bonucci", "De Ligt", "Alex Sandro",
                    "Locatelli", "Rabiot", "McKennie", "Chiesa", "Vlahović", "Di Maria"
                }
            },
            new FootballTeam
            {
                Name = "Paris Saint-Germain",
                Country = "France",
                Players = new string[]
                {
                    "Navas", "Hakimi", "Marquinhos", "Kimpembe", "Sergio Ramos",
                    "Verratti", "Paredes", "Gueye", "Messi", "Mbappé", "Neymar"
                }
            },
            new FootballTeam
            {
                Name = "Chelsea",
                Country = "England",
                Players = new string[]
                {
                    "Mendy", "Azpilicueta", "Silva", "Koulibaly", "James",
                    "Kanté", "Jorginho", "Mount", "Sterling", "Havertz", "Pulisic"
                }
            },
            new FootballTeam
            {
                Name = "AC Milan",
                Country = "Italy",
                Players = new string[]
                {
                    "Maignan", "Kalulu", "Romagnoli", "Tomori", "Hernandez",
                    "Kessie", "Bennacer", "Tonali", "Leão", "Giroud", "Rafael Leão"
                }
            },
            new FootballTeam
            {
                Name = "Atletico Madrid",
                Country = "Spain",
                Players = new string[]
                {
                    "Oblak", "Trippier", "Giménez", "Savic", "Hermoso",
                    "Koke", "Saúl", "Llorente", "Griezmann", "Felix", "Correa"
                }
            }
        };

        static void Main(string[] args)
        {
            Console.WriteLine("Список команд на сервере:");
            foreach (var t in teams)
            {
                Console.WriteLine($"{t.Name} ({t.Country}) - {string.Join(", ", t.Players)}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }

    public class FootballTeam
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public string[] Players { get; set; }
    }
}
