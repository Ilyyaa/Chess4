using System;
using System.Collections.Generic;

namespace Chess4.Models;

public partial class Playertournament
{
    public int? Idplayer { get; set; }

    public int? Idtournament { get; set; }

    public int Idplayertournament { get; set; }

    public int? Score { get; set; }

    public int? Sonnebornberger { get; set; }

    public virtual Player? IdplayerNavigation { get; set; }

    public virtual Tournament? IdtournamentNavigation { get; set; }
}
