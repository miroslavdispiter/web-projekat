using Autobuski_Prevoznik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Autobuski_Prevoznik
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            List<Putnik> putnici = Data.ReadPutnici("~/App_Data/putnici.csv");
            HttpContext.Current.Application["putnici"] = putnici;

            List<Sluzbenik> sluzbenici = Data.ReadSluzbenici("~/App_Data/sluzbenici.csv");
            HttpContext.Current.Application["sluzbenici"] = sluzbenici;

            List<Administrator> administratori = Data.ReadAdministratori("~/App_Data/administratori.csv");
            HttpContext.Current.Application["administratori"] = administratori;

            List<Polazak> polasci = Data.ReadPolasci("~/App_Data/polasci.csv");
            HttpContext.Current.Application["polasci"] = polasci;

            List<Rezervacija> rezervacije = Data.ReadRezervacije("~/App_Data/rezervacije.csv", putnici, polasci);
            HttpContext.Current.Application["rezervacije"] = rezervacije;
        }
    }
}
