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

namespace MeuSistemaImobiliario.Pages_Pessoas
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pessoas = await _context.pessoas.FindAsync(id);
            if (pessoas != null)
            {
                Pessoas = pessoas;
                _context.pessoas.Remove(Pessoas);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
