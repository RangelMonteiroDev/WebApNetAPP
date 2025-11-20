using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using propertyCad.Domain.Entitys;
using propertyCad.Infraestrutura.Data;

namespace MeuSistemaImobiliario.Pages_Imovel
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
        public Imovel Imovel { get; set; } = default!;


        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var imovel =  await _context.imovels.FirstOrDefaultAsync(m => m.ImovelID == id);
            if (imovel == null)
            {
                return NotFound();
            }
            Imovel = imovel;
            ViewData["PessoaID"] = new SelectList(_context.pessoas, "PessoaID", "Name");
            ViewData["ImovelTipoID"] = new SelectList(_context.tipoImovels, "ImovelTipoID", "Descricao");
            ViewData["UsuarioID"] = new SelectList(_context.usuarios, "UsuarioID", "Nome");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            /*if (!ModelState.IsValid)
            {   
                ViewData["PessoaID"] = new SelectList(_context.pessoas, "PessoaID", "Name");
                ViewData["ImovelTipoID"] = new SelectList(_context.tipoImovels, "ImovelTipoID", "Descricao");
                ViewData["UsuarioID"] = new SelectList(_context.usuarios, "UsuarioID", "Nome");
                return Page();
            }*/

            _context.Attach(Imovel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ImovelExists(Imovel.ImovelID))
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

        private bool ImovelExists(int id)
        {
            return _context.imovels.Any(e => e.ImovelID == id);
        }
    }
}
