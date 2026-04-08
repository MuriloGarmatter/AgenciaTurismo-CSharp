using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace GerenciamentoAgenciaTurismo.Pages
{
    public class CreatePacoteCompletoModel : PageModel
    {
        [BindProperty]
        public PacoteCompletoInputModel Pacote { get; set; }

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

    public class PacoteCompletoInputModel
    {
        [Required]
        [MinLength(3)]
        public string Titulo { get; set; }

        [Required]
        [Range(1, 100000)]
        public decimal Preco { get; set; }
    }
}