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

namespace Chess4.Pages.Games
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
        public Game Game { get; set; } = default!;

        public SelectList ResultList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var game =  await _context.Games.FirstOrDefaultAsync(m => m.Idgame == id);
            if (game == null)
            {
                return NotFound();
            }

            ResultList = new SelectList(
                await _context.Results
                    .OrderBy(p => p.Result1)
                    .ToListAsync(),
                "Idresult",
                "Result1"
            );

            Game = game;
           ViewData["Result"] = ResultList;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ResultList = new SelectList(
                    await _context.Results.OrderBy(p => p.Result1).ToListAsync(),
                    "Idresult",
                    "Result1"
                );
                return Page();
            }

            var gameToUpdate = await _context.Games.FindAsync(Game.Idgame);
            if (gameToUpdate == null)
            {
                return NotFound();
            }
            gameToUpdate.Idresult = Game.Idresult;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GameExists(Game.Idgame))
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

        private bool GameExists(int id)
        {
            return _context.Games.Any(e => e.Idgame == id);
        }
    }
}
