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

namespace MeuSistemaImobiliario.Pages_Pessoas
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
        public Pessoas Pessoas { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pessoas =  await _context.pessoas.FirstOrDefaultAsync(m => m.PessoaID == id);
            if (pessoas == null)
            {
                return NotFound();
            }
            Pessoas = pessoas;
        
           ViewData["PessoaTipoID"] = new SelectList(_context.pessoaTipos, "PessoaTipoID", "Descricao");
           ViewData["UsuarioID"] = new SelectList(_context.usuarios, "UsuarioID", "Nome");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            /*if (!ModelState.IsValid)
            {
                return Page();
            }*/

            _context.Attach(Pessoas).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PessoasExists(Pessoas.PessoaID))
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

        private bool PessoasExists(int id)
        {
            return _context.pessoas.Any(e => e.PessoaID == id);
        }
    }
}
