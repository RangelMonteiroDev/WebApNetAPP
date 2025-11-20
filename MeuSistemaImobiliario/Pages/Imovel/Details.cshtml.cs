using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using propertyCad.Domain.Entitys;
using propertyCad.Infraestrutura.Data;

namespace MeuSistemaImobiliario.Pages_Imovel
{
    public class DetailsModel : PageModel
    {
        private readonly propertyCad.Infraestrutura.Data.DataDbContext _context;

        public DetailsModel(propertyCad.Infraestrutura.Data.DataDbContext context)
        {
            _context = context;
        }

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
    }
}
