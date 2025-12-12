using System;
using System.Collections.Generic;

namespace Chess4.Models;

public partial class Result
{
    public int Idresult { get; set; }

    public string? Result1 { get; set; }

    public virtual ICollection<Game> Games { get; set; } = new List<Game>();
}
