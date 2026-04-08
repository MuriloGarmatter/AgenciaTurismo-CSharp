using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace GerenciamentoAgenciaTurismo.Pages
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        [BindProperty]
        public PacoteInputModel Pacote { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            return RedirectToPage("Index");
        }
    }

    public class PacoteInputModel
    {
        [Required]
        [MinLength(3)]
        public string Titulo { get; set; }
    }
}