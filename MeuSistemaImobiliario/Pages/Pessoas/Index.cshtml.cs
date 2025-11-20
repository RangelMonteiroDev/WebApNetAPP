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
    public class IndexModel : PageModel
    {
        private readonly propertyCad.Infraestrutura.Data.DataDbContext _context;

        public IndexModel(propertyCad.Infraestrutura.Data.DataDbContext context)
        {
            _context = context;
        }

        
        public IList<Pessoas> Pessoas { get;set; } = default!;

        [Authorize]
        public async Task OnGetAsync()
        {
            Pessoas = await _context.pessoas
                .Include(p => p.PessoaTipo).ToListAsync();
        }
    }
}
