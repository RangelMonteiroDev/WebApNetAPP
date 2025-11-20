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
    public class IndexModel : PageModel
    {
        private readonly propertyCad.Infraestrutura.Data.DataDbContext _context;

        public IndexModel(propertyCad.Infraestrutura.Data.DataDbContext context)
        {
            _context = context;
        }

        public IList<Imovel> Imovel { get;set; } = default!;

        [Authorize]
        public async Task OnGetAsync()
        {
            Imovel = await _context.imovels.ToListAsync();
        }
    }
}
