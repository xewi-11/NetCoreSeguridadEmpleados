using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetCoreSeguridadEmpleados.Filters;
using NetCoreSeguridadEmpleados.Models;
using NetCoreSeguridadEmpleados.Repositories;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NetCoreSeguridadEmpleados.Controllers
{
    public class EmpleadosController : Controller
    {
        private RepositoryHospital repo;
        public EmpleadosController(RepositoryHospital repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Empleado> empleados = await this.repo.GetEmpleados();
            return View(empleados);
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> Details(int id)
        {
            Empleado empleado = await this.repo.FindEmpleadoAsync(id);
            return View(empleado);
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> PerfilEmpleado()
        {
            
            return View();
        }
        [AuthorizeEmpleados(Policy ="SOLOJEFES")]
        public async Task<IActionResult> Compis()
        {
            //RECUPERAMOS EL CLAIM DEL USUARIO VALIDADO

            string dato = HttpContext.User.FindFirstValue("Dept");
            int idDept = int.Parse(dato);
            List<Empleado> compis = await this.repo.GetEmpleadosDepartamentosAsync(idDept);
            return View(compis);
        }

        [AuthorizeEmpleados]
        [HttpPost]
        public async Task<IActionResult> Compis(int incremento)
        {
            string dato = HttpContext.User.FindFirstValue("Dept");
            int idDept = int.Parse(dato);
            await this.repo.UpdateSalarioEmpleadosAsync(idDept, incremento);
            List<Empleado> empleados = await this.repo.GetEmpleadosDepartamentosAsync(idDept);
            return View(empleados);
        }

        [AuthorizeEmpleados(Policy = "AdminOnly")]
        public IActionResult AdminEmpleados()
        {
            return View();
        }

        [AuthorizeEmpleados(Policy = "SoloRicos")]
        public IActionResult Zonanoble()
        {
            return View();
        }

        [AuthorizeEmpleados]
        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            await this.repo.DeleteEmpleadosAsync(id);
            return RedirectToAction("Index");
        }

        [AuthorizeEmpleados(Policy = "Subordinados")]
        public async Task<IActionResult> DeleteEmpleadoAll(int id)
        {
            await this.repo.DeleteEmpleadosAsync(id);
            return RedirectToAction("Index");
        }
    }
}
