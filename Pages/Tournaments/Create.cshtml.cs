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

namespace Chess4.Pages.Tournaments
{

    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly Chess4.Models.ChesstoursContext _context;

        public CreateModel(Chess4.Models.ChesstoursContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Tournament Tournament { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            try
            {
                _context.Tournaments.Add(Tournament);
                await _context.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                return BadRequest("Неправильный ввод");
            }

            return RedirectToPage("./Index");
        }
    }
}
