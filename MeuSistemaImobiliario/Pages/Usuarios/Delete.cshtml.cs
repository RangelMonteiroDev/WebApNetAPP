using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Entitys;
using propertyCad.Infraestrutura.Data;
using Microsoft.AspNetCore.Authorization;

namespace MeuSistemaImobiliario.Pages_Usuarios
{   
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly propertyCad.Infraestrutura.Data.DataDbContext _context;

        public DeleteModel(propertyCad.Infraestrutura.Data.DataDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Usuarios Usuarios { get; set; } = default!;

        [Authorize]
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarios = await _context.usuarios.FirstOrDefaultAsync(m => m.UsuarioID == id);

            if (usuarios is not null)
            {
                Usuarios = usuarios;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarios = await _context.usuarios.FindAsync(id);
            if (usuarios != null)
            {
                Usuarios = usuarios;
                _context.usuarios.Remove(Usuarios);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
