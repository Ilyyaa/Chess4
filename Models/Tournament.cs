using System;
using System.Collections.Generic;

namespace Chess4.Models;

public partial class Tournament
{
    public int Idtournament { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly Startdate { get; set; }

    public DateOnly Enddate { get; set; }

    public virtual ICollection<Playertournament> Playertournaments { get; set; } = new List<Playertournament>();

    public virtual ICollection<Round> Rounds { get; set; } = new List<Round>();
}
