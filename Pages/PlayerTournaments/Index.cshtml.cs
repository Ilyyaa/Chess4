using Chess4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chess4.Pages.PlayerTournaments
{

    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly Chess4.Models.ChesstoursContext _context;

        public IndexModel(Chess4.Models.ChesstoursContext context)
        {
            _context = context;
        }

        public IList<Playertournament> Playertournament { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Playertournament = await _context.Playertournaments
                .Include(p => p.IdplayerNavigation)
                .Include(p => p.IdtournamentNavigation).ToListAsync();
        }
    }
}
