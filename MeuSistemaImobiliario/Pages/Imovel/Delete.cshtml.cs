using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using propertyCad.Domain.Entitys;
using propertyCad.Infraestrutura.Data;

namespace MeuSistemaImobiliario.Pages_Imovel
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
        public Imovel Imovel { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var imovel = await _context.imovels.FirstOrDefaultAsync(m => m.ImovelID == id);

            if (imovel is not null)
            {
                Imovel = imovel;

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

            var imovel = await _context.imovels.FindAsync(id);
            if (imovel != null)
            {
                Imovel = imovel;
                _context.imovels.Remove(Imovel);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
