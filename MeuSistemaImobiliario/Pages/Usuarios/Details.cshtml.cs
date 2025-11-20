using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Entitys;
using propertyCad.Infraestrutura.Data;

namespace MeuSistemaImobiliario.Pages_Usuarios
{
    public class DetailsModel : PageModel
    {
        private readonly propertyCad.Infraestrutura.Data.DataDbContext _context;

        public DetailsModel(propertyCad.Infraestrutura.Data.DataDbContext context)
        {
            _context = context;
        }

        public Usuarios Usuarios { get; set; } = default!;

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
    }
}
