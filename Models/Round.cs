using System;
using System.Collections.Generic;

namespace Chess4.Models;

public partial class Round
{
    public int Idround { get; set; }

    public int? Idtournament { get; set; }

    public virtual ICollection<Game> Games { get; set; } = new List<Game>();

    public virtual Tournament? IdtournamentNavigation { get; set; }
}
