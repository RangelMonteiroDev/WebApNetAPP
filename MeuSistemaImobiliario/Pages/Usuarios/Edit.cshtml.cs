using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Entitys;
using propertyCad.Infraestrutura.Data;
using Microsoft.AspNetCore.Authorization;

namespace MeuSistemaImobiliario.Pages_Usuarios
{   
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly propertyCad.Infraestrutura.Data.DataDbContext _context;

        public EditModel(propertyCad.Infraestrutura.Data.DataDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Usuarios Usuarios { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarios =  await _context.usuarios.FirstOrDefaultAsync(m => m.UsuarioID == id);
            if (usuarios == null)
            {
                return NotFound();
            }
            Usuarios = usuarios;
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

            _context.Attach(Usuarios).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuariosExists(Usuarios.UsuarioID))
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

        private bool UsuariosExists(int id)
        {
            return _context.usuarios.Any(e => e.UsuarioID == id);
        }
    }
}
