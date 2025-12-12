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

    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly Chess4.Models.ChesstoursContext _context;

        public DeleteModel(Chess4.Models.ChesstoursContext context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var playertournament = await _context.Playertournaments.FindAsync(id);
            if (playertournament != null)
            {
                Playertournament = playertournament;
                _context.Playertournaments.Remove(Playertournament);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
