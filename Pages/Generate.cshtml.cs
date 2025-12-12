using Chess4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Chess4.Pages
{

    [Authorize(Roles = "Admin")]
    public class GenerateModel : PageModel
    {
        private readonly ChesstoursContext _context;

        public GenerateModel(ChesstoursContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int TournamentId { get; set; }

        [BindProperty]
        public Tournament Tournament { get; set; } = default!;

        public SelectList TournamentList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {

            TournamentList = new SelectList(
                await _context.Tournaments
                    .OrderBy(t => t.Name)
                    .ToListAsync(),
                "Idtournament",
                "Name"
            );

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                "SELECT chess.generate_round_robin({0});", Tournament.Idtournament);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }

            TempData["msg"] = "Раунды успешно созданы!";
            return RedirectToPage("./Generate");
        }
    }
}
