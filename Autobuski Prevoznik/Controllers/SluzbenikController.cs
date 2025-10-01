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
            // autorizacijaa
            if (Session["sluzbenik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            List<Polazak> polasci = (List<Polazak>)HttpContext.Application["polasci"];
            return View(polasci);
        }

        public ActionResult RezervacijeZaPolazak(string polazakId, string filterJmbg = "", string filterIme = "", string filterPrezime = "", string filterStatus = "", string sortBy = "", string sortOrder = "asc")
        {
            if (Session["sluzbenik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            List<Rezervacija> rezervacije = ((List<Rezervacija>)HttpContext.Application["rezervacije"])
                                .Where(r => r.Polazak.Id == polazakId)
                                .ToList();

            // filtriranje
            if (!string.IsNullOrEmpty(filterJmbg))
                rezervacije = rezervacije.Where(r => r.Putnik.JMBG.Contains(filterJmbg)).ToList();
            if (!string.IsNullOrEmpty(filterIme))
                rezervacije = rezervacije.Where(r => r.Putnik.Ime.ToLower().Contains(filterIme.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterPrezime))
                rezervacije = rezervacije.Where(r => r.Putnik.Prezime.ToLower().Contains(filterPrezime.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterStatus))
                rezervacije = rezervacije.Where(r => r.Status.Equals(filterStatus, StringComparison.OrdinalIgnoreCase)).ToList();

            // sortiranje
            switch (sortBy)
            {
                case "jmbg":
                    rezervacije = sortOrder == "asc" ? rezervacije.OrderBy(r => r.Putnik.JMBG).ToList()
                                                              : rezervacije.OrderByDescending(r => r.Putnik.JMBG).ToList(); 
                    break;
                case "ime":
                    rezervacije = sortOrder == "asc" ? rezervacije.OrderBy(r => r.Putnik.Ime).ToList()
                                                             : rezervacije.OrderByDescending(r => r.Putnik.Ime).ToList(); 
                    break;
                case "prezime":
                    rezervacije = sortOrder == "asc" ? rezervacije.OrderBy(r => r.Putnik.Prezime).ToList()
                                                                 : rezervacije.OrderByDescending(r => r.Putnik.Prezime).ToList(); 
                    break;
                case "status":
                    rezervacije = sortOrder == "asc" ? rezervacije.OrderBy(r => r.Status).ToList()
                                                               : rezervacije.OrderByDescending(r => r.Status).ToList(); 
                    break;
            }

            ViewBag.PolazakId = polazakId;
            ViewBag.FilterStatus = filterStatus;
            ViewBag.SortBy = sortBy;
            ViewBag.SortOrder = sortOrder;
            return View(rezervacije);
        }

        public ActionResult KreirajPolazak()
        {
            if (Session["sluzbenik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            return View();
        }

        [HttpPost]
        public ActionResult KreirajPolazak(string datumPolaska, string datumDolaska, string mestoPolaska, string mestoDolaska, int brojMesta)
        {
            if (Session["sluzbenik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            // Validacija datuma polaska
            if (!DateTime.TryParseExact(datumPolaska, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedDatumPolaska))
            {
                ViewBag.Message = "Datum polaska mora biti u formatu: dd/MM/yyyy HH:mm";
                return View();
            }

            if (!DateTime.TryParseExact(datumDolaska, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedDatumDolaska))
            {
                ViewBag.Message = "Datum dolaska mora biti u formatu: dd/MM/yyyy HH:mm";
                return View();
            }

            // dodatno
            if (parsedDatumDolaska <= parsedDatumPolaska)
            {
                ViewBag.Message = "Datum dolaska mora biti posle datuma polaska.";
                return View();
            }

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
            if (Session["sluzbenik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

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