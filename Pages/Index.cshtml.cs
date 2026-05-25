using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewComponents;

namespace ASP.CORE_3381027.Pages
{
    public class IndexModel : PageModel
    {
        public string visitante { get; set; }
        public string fecha { get; set; }

        public DateTime FechaCreacion { get; set; } = new DateTime(2026, 5, 15);

        public int DiasTrascurridos { get; set; }

        public List<string> visitantes = new List<string>();
       
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            visitante = "Romero";
            fecha = DateTime.Now.ToString();

            visitantes.Add("Matias");
            visitantes.Add("Mocaela");
            visitantes.Add("Andres");
            visitantes.Add("Marta");

            DateTime fechaActual = DateTime.Now;

            DiasTranscurridos = (fechaActual - FechaCreacion).Days;


        }
    }
}
