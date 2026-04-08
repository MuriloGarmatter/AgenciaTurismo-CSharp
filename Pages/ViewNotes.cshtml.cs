using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GerenciamentoAgenciaTurismo.Pages
{
    public class ViewNotesModel : PageModel
    {
        private readonly string _path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/files");

        [BindProperty]
        public string ConteudoNota { get; set; }

        public List<string> Arquivos { get; set; } = new();

        public string ConteudoSelecionado { get; set; }

        public void OnGet(string fileName)
        {
            if (!Directory.Exists(_path))
                Directory.CreateDirectory(_path);

            Arquivos = Directory.GetFiles(_path, "*.txt")
                                .Select(Path.GetFileName)
                                .ToList();

            if (!string.IsNullOrEmpty(fileName))
            {
                var safeFileName = Path.GetFileName(fileName);
                var fullPath = Path.Combine(_path, safeFileName);

                if (System.IO.File.Exists(fullPath))
                {
                    ConteudoSelecionado = System.IO.File.ReadAllText(fullPath);
                }
            }
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(ConteudoNota))
                return Page();

            if (!Directory.Exists(_path))
                Directory.CreateDirectory(_path);

            var fileName = $"nota_{DateTime.Now.Ticks}.txt";
            var fullPath = Path.Combine(_path, fileName);

            System.IO.File.WriteAllText(fullPath, ConteudoNota);

            return RedirectToPage();
        }
    }
}