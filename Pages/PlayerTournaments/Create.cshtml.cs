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
    public class CreateModel : PageModel
    {
        private readonly Chess4.Models.ChesstoursContext _context;

        public CreateModel(Chess4.Models.ChesstoursContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Playertournament PlayerTournament { get; set; } = default!;

        public SelectList PlayerList { get; set; } = default!;
        public SelectList TournamentList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            PlayerList = new SelectList(
                await _context.Players
                    .OrderBy(p => p.Name)
                    .ToListAsync(),
                "Idplayer",
                "Name"
            );

            TournamentList = new SelectList(
                await _context.Tournaments
                    .OrderBy(t => t.Name)
                    .ToListAsync(),
                "Idtournament",
                "Name"
            );

            return Page();
        }

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PlayerList = new SelectList(
                    await _context.Players
                        .OrderBy(p => p.Name)
                        .ToListAsync(),
                    "Idplayer",
                    "Name"
                );

                TournamentList = new SelectList(
                    await _context.Tournaments
                        .OrderBy(t => t.Name)
                        .ToListAsync(),
                    "Idtournament",
                    "Name"
                );
                return Page();
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    _context.Playertournaments.Add(PlayerTournament);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return RedirectToPage("./Index");
                }
                catch (DbUpdateException ex)
                {
                    await transaction.RollbackAsync();
                    return BadRequest("Этот игрок уже участвует в этом турнире");
                }
            }
        }
    }
}
