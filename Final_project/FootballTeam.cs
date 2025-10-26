using System;

namespace Client
{
    [Serializable]
    public class FootballTeam
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public string LogoPath { get; set; }
        public string[] Players { get; set; }
    }
}
