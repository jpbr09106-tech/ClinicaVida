
using Microsoft.AspNetCore.Mvc;
using ClinicaVida.Web.Models;
using System.Collections.Generic;
using System.Linq;

namespace ClinicaVida.Web.Controllers;

public class EspecialidadesController : Controller
{
    public IActionResult Index()
    {
        var contagem = new Dictionary<int, int>();

        foreach (var e in ClinicaEmMemoria.Especialidades)
        {
            contagem[e.Id] = ClinicaEmMemoria.Medicos.Count(
                m => m.EspecialidadeId == e.Id
            );
        }

        ViewBag.MedicosPorEspecialidade = contagem;

        return View(ClinicaEmMemoria.Especialidades);
    }
}
