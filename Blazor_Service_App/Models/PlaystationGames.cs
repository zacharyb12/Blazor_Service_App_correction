namespace Blazor_Service_App.Models
{
    public class PlaystationGames
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string[] Genre { get; set; }

        public string[] Developers { get; set; }

        public string[] Publishers { get; set; }

        public Dictionary<string,string> ReleaseDates { get; set; }
    }
}

/*
 {
    "id": 1,

    "name": "#killallzombies",

    "genre": [
      "Shooter"
    ],

    "developers": [
      "Beatshapers"
    ],

    "publishers": [
      "Beatshapers"
    ],

    "releaseDates": {
      "Japan"        : "Unreleased",
      "NorthAmerica" : "Nov 12, 2014",
      "Europe"       : "Oct 28, 2014",
      "Australia"    : "Oct 28, 2014"
    }
  },
 */
