using Microsoft.EntityFrameworkCore;
using NetCoreSeguridadEmpleados.Data;
using NetCoreSeguridadEmpleados.Models;

namespace NetCoreSeguridadEmpleados.Repositories
{
    public class RepositoryHospital
    {
            private readonly HospitalContext context;
    
            public RepositoryHospital(HospitalContext context)
            {
                this.context = context;
            }

            public async Task<List<Empleado>> GetEmpleados()
            {
                return await this.context.Empleados.ToListAsync();
            }
        public async Task<Empleado> FindEmpleadoAsync(int idEmpleado)
        {
            return await this.context.Empleados.FirstOrDefaultAsync(e => e.IdEmpleado == idEmpleado);
        }
        public async Task<List<Empleado>>GetEmpleadosDepartamentosAsync(int idDepartamento)
        {
            return await this.context.Empleados.Where(e => e.IdDepartamento == idDepartamento).ToListAsync();
        }
        public async Task UpdateSalarioEmpleadosAsync(int idDepartamento, int incremento)
        {
            var empleados = await this.GetEmpleadosDepartamentosAsync(idDepartamento);
            foreach (var empleado in empleados)
            {
                empleado.Salario += incremento;
            }
            await this.context.SaveChangesAsync();
        }
        public async Task<Empleado>LogInEmpleadoAsync(string apellido, int idEmpleado)
        {
            Empleado empleado = await this.context.Empleados.FirstOrDefaultAsync(z => z.Apellido == apellido && z.IdEmpleado == idEmpleado);
            return empleado;
        }
        public async Task DeleteEmpleadosAsync(int id)
        {
            Empleado emp= await this.context.Empleados.FirstOrDefaultAsync(e => e.IdEmpleado == id);
             this.context.Empleados.Remove(emp);
            await this.context.SaveChangesAsync();
        }
        public async Task<bool> FindSubordinadosAsync(int id)
        {
            bool subs = await this.context.Empleados.AnyAsync(e => e.Dir == id);
            return subs;
        }
        public async Task DeleteAllEmpleadosAsync(int id)
        {
            List<Empleado> emp = await this.context.Empleados.Where(e => e.IdEmpleado == id).ToListAsync();
            this.context.Empleados.RemoveRange(emp);
            await this.context.SaveChangesAsync();
        }
    }
}
