using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace NetCoreSeguridadEmpleados.Filters
{
    public class AuthorizeEmpleadosAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //POR AHORA SOLAMENTE NOS INTERESA VALIDAR SI EXISTE O NO EL EMPLEADO
            


            var user=context.HttpContext.User;
            //NECESITAMOS EL ACTION Y EL CONTROLLER DE DONDE EL USUARIO A PULSADO 
            //PARA ELLO TENEMOS ROUTEVALUES QUE CONTIENE LA INFORMACION
            //RouteData["controller"] y RouteData["action"]

            string controller = context.RouteData.Values["controller"].ToString();
            string action = context.RouteData.Values["action"].ToString();

            var id = context.RouteData.Values["id"];
            ITempDataProvider provider = context.HttpContext.RequestServices.GetService<ITempDataProvider>();

            //ESTA CLASE CONTIENE EL TEMP DATA DE NUESTRA APP

            var tempData=provider.LoadTempData(context.HttpContext);
            //ALMACENAMOS LA INFORMACION DENTRO DE TEMP DATA PARA MOSTRAR MENSAJES EN LA VISTA

            tempData["controller"] = controller;
            tempData["action"] = action;
            //DEBEMOS PREGUNTAR POR EL ID

            if (id != null)
            {
                tempData["id"] = id.ToString();
            }
            else
            {
                tempData.Remove("id");
            }

            //REASIGNAMOS EL TEMPPDATA PARA NUESTRA APP

            provider.SaveTempData(context.HttpContext, tempData);

            if (user.Identity.IsAuthenticated==false)
            {
                //SI NO ESTA AUTENTICADO LO ENVIAMOS A LOGIN
                context.Result = this.GetRoute("Managed", "LogIn");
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
