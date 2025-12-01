using Microsoft.AspNetCore.Mvc;

namespace EscolaMusica.Controllers
{
    public class ErrorController : Controller
    {
        // Esta Action será chamada pelo middleware app.UseStatusCodePagesWithReExecute("/Error/{0}")
        // O valor {code} virá diretamente do middleware (404, 403, 500, etc.)
        [Route("Error/{code:int}")]
        public IActionResult ErrorHandler(int code)
        {
            // Trata o código 500 especificamente (se configurado com UseExceptionHandler)
            if (code == 500)
            {
                // Opcional: registrar o erro no Log
                // _logger.LogError($"Erro interno do servidor acionado. Status Code: {code}");

                // Retorna a view 500
                return View("~/Views/Shared/500.cshtml");
            }

            // Trata o código 403 (Acesso Negado)
            if (code == 403)
            {
                // Retorna a view 403
                return View("~/Views/Shared/403.cshtml");
            }

            // Trata o código 404 (Não Encontrado)
            if (code == 404)
            {
                // Retorna a view 404
                return View("~/Views/Shared/404.cshtml");
            }

            // Fallback para outros códigos de erro (401, 503, etc.)
            // Se você tiver uma view genérica (Error.cshtml) ou uma view específica para o código
            ViewBag.StatusCode = code;
            return View("~/Views/Shared/Error.cshtml"); // View genérica
        }

        // Se você preferir ter uma Action específica para 500, use esta:
        [Route("Error/500")]
        public IActionResult Error500()
        {
            // Opcional: Você pode querer logar a exceção que levou ao 500 aqui
            return View("~/Views/Shared/500.cshtml");
        }
    }
}