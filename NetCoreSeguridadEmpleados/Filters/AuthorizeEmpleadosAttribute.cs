using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NetCoreSeguridadEmpleados.Filters
{
    public class AuthorizeEmpleadosAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //POR AHORA SOLAMENTE NOS INTERESA VALIDAR SI EXISTE O NO EL EMPLEADO

            var user=context.HttpContext.User;
            if(user.Identity.IsAuthenticated==false)
            {
                //SI NO ESTA AUTENTICADO LO ENVIAMOS A LOGIN
                context.Result = this.GetRoute("Managed", "LogIn");
            }
            else
            {
                //COMPROBAMOS LOS ROLES TENEMOS EN CUENTA MYUSCULAS Y MINUSCULAS
                if(user.IsInRole("DIRECTOR") ==false && user.IsInRole("ANALISTA")==false && user.IsInRole("PRESIDENTE")==false)
                {
                    context.Result = this.GetRoute("Managed", "ErrorAcceso");
                }
                else
                {
                    
                }
            }
              
            
        }
        //EN ALGUN MOMENTO
        //TENDREMOS MAS REDERICIONES QUE SOLO A LOGIN POR LO QUE CREAMOS UN METODO PARA REDIRECCIONAR
        private RedirectToRouteResult GetRoute(string controller,string accion)
        {
            RouteValueDictionary routeValue = new RouteValueDictionary(
                new
                {
                    controller = controller,
                    action = accion

                }
                );
            RedirectToRouteResult routeResult = new RedirectToRouteResult(routeValue);
            return routeResult;
        }
    }
}
