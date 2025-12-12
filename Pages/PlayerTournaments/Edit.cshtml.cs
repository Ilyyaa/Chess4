using Chess4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chess4.Pages.PlayerTournaments
{

    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly Chess4.Models.ChesstoursContext _context;

        public EditModel(Chess4.Models.ChesstoursContext context)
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

            var playertournament =  await _context.Playertournaments.FirstOrDefaultAsync(m => m.Idplayertournament == id);
            if (playertournament == null)
            {
                return NotFound();
            }
            Playertournament = playertournament;
           ViewData["Idplayer"] = new SelectList(_context.Players, "Idplayer", "Idplayer");
           ViewData["Idtournament"] = new SelectList(_context.Tournaments, "Idtournament", "Idtournament");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Playertournament).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayertournamentExists(Playertournament.Idplayertournament))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool PlayertournamentExists(int id)
        {
            return _context.Playertournaments.Any(e => e.Idplayertournament == id);
        }
    }
}
