using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MeuSistemaImobiliario.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using propertyCad.Infraestrutura.Data;

namespace MeuSistemaImobiliario.Pages.Login
{
    public class LoginModel : PageModel
{
    private readonly DataDbContext _context;

    public LoginModel(DataDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public LoginUsers login { get; set; } = default!;

    public string ErrorMessage{get;set;}

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var usuario = _context.usuarios
            .FirstOrDefault(x => x.Login == login.LoginUser  && x.Senha == login.Senha);

        if (usuario == null)
        {
            ErrorMessage = "Usuário ou senha inválidos";
            return Page();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim("UsuarioID", usuario.UsuarioID.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );

        return RedirectToPage("/Index"); // página inicial após login
    }
}
}