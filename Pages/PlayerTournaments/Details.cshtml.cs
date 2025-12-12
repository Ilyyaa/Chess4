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
    public class DetailsModel : PageModel
    {
        private readonly Chess4.Models.ChesstoursContext _context;

        public DetailsModel(Chess4.Models.ChesstoursContext context)
        {
            _context = context;
        }

        public Playertournament Playertournament { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var playertournament = await _context.Playertournaments.FirstOrDefaultAsync(m => m.Idplayertournament == id);
            if (playertournament == null)
            {
                return NotFound();
            }
            else
            {
                Playertournament = playertournament;
            }
            return Page();
        }
    }
}
