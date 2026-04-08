using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GerenciamentoAgenciaTurismo.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Usuario { get; set; }

        [BindProperty]
        public string Senha { get; set; }

        public string MensagemErro { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Usuario == "admin" && Senha == "123")
            {
                var claims = new List<Claim> {
                    new Claim(ClaimTypes.Name, Usuario)
                };
                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("CookieAuth", principal);

                return RedirectToPage("/PacotesTuristicos/Index");
            }

            MensagemErro = "Usuário ou senha inválidos!";
            return Page();
        }

        public async Task<IActionResult> OnGetSairAsync()
        {
            await HttpContext.SignOutAsync("CookieAuth");

            return RedirectToPage("/Login");
        }
    }
}