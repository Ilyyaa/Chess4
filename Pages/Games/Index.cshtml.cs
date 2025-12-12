using Chess4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chess4.Pages.Games
{

    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly Chess4.Models.ChesstoursContext _context;

        public IndexModel(Chess4.Models.ChesstoursContext context)
        {
            _context = context;
        }

        public IList<Game> Game { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Game = await _context.Games
                .Include(g => g.IdblackplayerNavigation)
                .Include(g => g.IdresultNavigation)
                .Include(g => g.IdroundNavigation)
                    .ThenInclude(r => r.IdtournamentNavigation)
                .Include(g => g.IdwhiteplayerNavigation).ToListAsync();
        }
    }
}
