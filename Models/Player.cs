using System;
using System.Collections.Generic;

namespace Chess4.Models;

public partial class Player
{
    public int Idplayer { get; set; }

    public string Name { get; set; } = null!;

    public int Rating { get; set; }

    public string? Phonenumber { get; set; }

    public virtual ICollection<Game> GameIdblackplayerNavigations { get; set; } = new List<Game>();

    public virtual ICollection<Game> GameIdwhiteplayerNavigations { get; set; } = new List<Game>();

    public virtual ICollection<Playertournament> Playertournaments { get; set; } = new List<Playertournament>();
}
