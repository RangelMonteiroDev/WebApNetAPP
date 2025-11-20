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

namespace MeuSistemaImobiliario.Pages_Pessoas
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
        ViewData["PessoaTipoID"] = new SelectList(_context.pessoaTipos, "PessoaTipoID", "Descricao");
        ViewData["UsuarioID"] = new SelectList(_context.usuarios, "UsuarioID", "Nome");
            return Page();
        }

        [BindProperty]
        public Pessoas Pessoas { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            /*if (!ModelState.IsValid)
            {
                return Page();
            }*/

            _context.pessoas.Add(Pessoas);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
