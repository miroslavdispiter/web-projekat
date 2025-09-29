using Autobuski_Prevoznik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Autobuski_Prevoznik.Controllers
{
    public class SluzbenikController : Controller
    {
        // GET: Sluzbenik
        public ActionResult Index()
        {
            List<Polazak> polasci = (List<Polazak>)HttpContext.Application["polasci"];
            return View(polasci);
        }

        public ActionResult RezervacijeZaPolazak(string polazakId)
        {
            List<Rezervacija> rezervacije = (List<Rezervacija>)HttpContext.Application["rezervacije"];

            var aktivne = rezervacije
                          .Where(r => r.Polazak.Id == polazakId && r.Status == "Aktivna")
                          .ToList();

            ViewBag.PolazakId = polazakId;
            return View(aktivne);
        }

        public ActionResult KreirajPolazak()
        {
            return View();
        }

        [HttpPost]
        public ActionResult KreirajPolazak(string datumPolaska, string datumDolaska, string mestoPolaska, string mestoDolaska, int brojMesta)
        {
            List<Polazak> polasci = (List<Polazak>)HttpContext.Application["polasci"];

            Polazak novi = new Polazak("",
                DateTime.ParseExact(datumPolaska, "dd/MM/yyyy HH:mm", null),
                DateTime.ParseExact(datumDolaska, "dd/MM/yyyy HH:mm", null),
                mestoPolaska,
                mestoDolaska,
                brojMesta);

            polasci.Add(novi);

            Data.SavePolasci(polasci, "~/App_Data/polasci.csv");
            HttpContext.Application["polasci"] = polasci;

            TempData["Message"] = "Polazak uspešno kreiran.";
            return RedirectToAction("Index");
        }

        public ActionResult ObrisiPolazak(string polazakId)
        {
            List<Polazak> polasci = (List<Polazak>)HttpContext.Application["polasci"];
            List<Rezervacija> rezervacije = (List<Rezervacija>)HttpContext.Application["rezervacije"];

            Polazak polazak = polasci.FirstOrDefault(p => p.Id == polazakId);
            if (polazak != null)
            {
                foreach (var r in rezervacije.Where(r => r.Polazak.Id == polazak.Id && r.Status == "Aktivna"))
                {
                    r.Status = "Otkazana";
                }

                polasci.Remove(polazak);

                Data.SavePolasci(polasci, "~/App_Data/polasci.csv");
                Data.SaveAllRezervacije(rezervacije, "~/App_Data/rezervacije.csv");

                HttpContext.Application["polasci"] = polasci;
                HttpContext.Application["rezervacije"] = rezervacije;

                TempData["Message"] = "Polazak obrisan i rezervacije su otkazane.";
            }

            return RedirectToAction("Index");
        }
    }
}