using System;
using System.Collections.Generic;

namespace Chess4.Models;

public partial class Game
{
    public int Idgame { get; set; }

    public int? Idwhiteplayer { get; set; }

    public int? Idblackplayer { get; set; }

    public int? Idresult { get; set; }

    public int? Idround { get; set; }

    public virtual Player? IdblackplayerNavigation { get; set; }

    public virtual Result? IdresultNavigation { get; set; }

    public virtual Round? IdroundNavigation { get; set; }

    public virtual Player? IdwhiteplayerNavigation { get; set; }
}
