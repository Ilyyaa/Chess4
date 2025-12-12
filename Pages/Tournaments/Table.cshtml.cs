using Chess4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;

namespace Chess4.Pages
{

    [Authorize]
    public class tournamenttableModel : PageModel
    {
        private readonly ChesstoursContext _context;

        [BindProperty(SupportsGet = true)]
        public int id { get; set; }

        public tournamenttableModel(ChesstoursContext context)
        {
            _context = context;
        }

        public List<TournamentTable> TournamentTables { get; set; }

        public async Task OnGetAsync()
        {
            TournamentTables = await _context.TournamentTables
                .FromSqlRaw(@"
                
                select p.IDPlayer, p.name, pt.Score, pt.Sonnebornberger 
                FROM chess.Player p JOIN chess.PlayerTournament pt 
                ON p.IDPlayer = pt.IDPlayer 
                WHERE IDTournament = {0}
                ORDER BY Score DESC, Sonnebornberger DESC;
            ", id)
                .ToListAsync();
        }

    }
}
