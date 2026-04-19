using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Api_Services_Rest
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {

            var cors = new EnableCorsAttribute("*", "*", "*");

            config.EnableCors(cors);


            config.Formatters.JsonFormatter.SerializerSettings.NullValueHandling 
                = NullValueHandling.Ignore;

            config.Formatters.JsonFormatter.SerializerSettings.ReferenceLoopHandling 
                = ReferenceLoopHandling.Ignore;
                
            config.Formatters.JsonFormatter.SerializerSettings.PreserveReferencesHandling 
                = PreserveReferencesHandling.Objects;
                
            config.Formatters.Remove(config.Formatters.XmlFormatter);
                
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
