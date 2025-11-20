using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Entitys;
using propertyCad.Infraestrutura.Data;

namespace MeuSistemaImobiliario.Pages_Pessoas
{
    public class DetailsModel : PageModel
    {
        private readonly propertyCad.Infraestrutura.Data.DataDbContext _context;

        public DetailsModel(propertyCad.Infraestrutura.Data.DataDbContext context)
        {
            _context = context;
        }

        public Pessoas Pessoas { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pessoas = await _context.pessoas.FirstOrDefaultAsync(m => m.PessoaID == id);

            if (pessoas is not null)
            {
                Pessoas = pessoas;

                return Page();
            }

            return NotFound();
        }
    }
}
