using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Entitys;
using propertyCad.Infraestrutura.Data;
using Microsoft.AspNetCore.Authorization;

namespace MeuSistemaImobiliario.Pages_Usuarios
{   
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly propertyCad.Infraestrutura.Data.DataDbContext _context;

        public CreateModel(propertyCad.Infraestrutura.Data.DataDbContext context)
        {
            _context = context;
        }

        
        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Usuarios Usuarios { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.usuarios.Add(Usuarios);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
