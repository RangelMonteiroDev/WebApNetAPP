using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using propertyCad.Domain.Entitys;
using propertyCad.Infraestrutura.Data;

namespace MeuSistemaImobiliario.Pages_Imovel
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
            ViewData["PessoaID"] = new SelectList(_context.pessoas, "PessoaID", "Name");
            ViewData["ImovelTipoID"] = new SelectList(_context.tipoImovels, "ImovelTipoID", "Descricao");
            ViewData["UsuarioID"] = new SelectList(_context.usuarios, "UsuarioID", "Nome");
            return Page();
        }

        [BindProperty]
        public Imovel Imovel { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            /*if (!ModelState.IsValid)
            {
                return Page();
            }*/

            _context.imovels.Add(Imovel);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
