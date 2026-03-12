using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using NetCoreSeguridadEmpleados.Models;
using NetCoreSeguridadEmpleados.Repositories;
using System.Security.Claims;

namespace NetCoreSeguridadEmpleados.Policies
{
    
        public class OverEliminarRequirement : AuthorizationHandler<OverEliminarRequirement>, IAuthorizationRequirement
        {
            protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, OverEliminarRequirement requirement)
            {
                if (context.User.HasClaim(z => z.Type == ClaimTypes.NameIdentifier) == false)
                {
                    context.Fail();
                }
                else
                {
                    HttpContext httpContext = context.Resource as HttpContext;

                    if (httpContext == null && context.Resource is AuthorizationFilterContext filterContext)
                    {
                        httpContext = filterContext.HttpContext;
                    }

                    if (httpContext != null)
                    {
                        var repo = httpContext.RequestServices.GetService<RepositoryHospital>();

                        string data = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                        int idEmpleado = int.Parse(data);

                        bool subs = await repo.FindSubordinadosAsync(idEmpleado);

                        if (subs == true)
                        {
                            context.Succeed(requirement);
                        }
                        else
                        {
                            context.Fail();
                        }
                    }
                    else
                    {
                        context.Fail();
                    }
                }


            }
        }
    }