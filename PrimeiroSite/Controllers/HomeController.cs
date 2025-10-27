using Microsoft.AspNetCore.Mvc;
using PrimeiroSite.Models;


namespace PrimeiroSite.Controllers;

public class HomeController : Controller
{

    public ViewResult Index(int? id)
    {
        return View(id);
    }

    [HttpGet]
    public IActionResult Responder()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Responder(Resposta form)
    {
        if (ModelState.IsValid)
        {
            Repositorio.AddResposta(form);
            return View("Obrigado");
        }
        else
        {
            return View(form);
        }
    }

    public IActionResult Resultados()
    {
        IEnumerable<Resposta> respostares = Repositorio.Respostas;
        return View(respostares);
    }
}
