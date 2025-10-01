using Autobuski_Prevoznik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Autobuski_Prevoznik.Controllers
{
    public class PutnikController : Controller
    {
        // GET: Putnik
        public ActionResult Index()
        {
            // autorizacija
            if (Session["putnik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            List<Polazak> polasci = (List<Polazak>)HttpContext.Application["polasci"];
            return View(polasci);
        }

        public ActionResult Rezervisi(string polazakId)
        {
            if (Session["putnik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            Putnik putnik = (Putnik)Session["putnik"];
            if (putnik == null)
            {
                return RedirectToAction("Index", "Authentication");
            }

            List<Polazak> polasci = (List<Polazak>)HttpContext.Application["polasci"];
            List<Rezervacija> rezervacije = (List<Rezervacija>)HttpContext.Application["rezervacije"];

            Polazak polazak = polasci.FirstOrDefault(p => p.Id == polazakId);
            if (polazak == null)
            {
                TempData["Message"] = "Nepostojeci polazak.";
                return RedirectToAction("Index");
            }

            bool vecImaRez = rezervacije.Any(r => r.Putnik.KorisnickoIme == putnik.KorisnickoIme && r.Polazak.Id == polazak.Id && r.Status == "Aktivna");

            if (vecImaRez)
            {
                TempData["Message"] = "Već imate rezervisano mesto za ovaj polazak. Dozvoljena je samo jedna rezervacija.";
                return RedirectToAction("Index");
            }

            if (polazak.BrojMesta <= 0)
            {
                TempData["Message"] = "Nema slobodnih mesta za izabrani polazak.";
                return RedirectToAction("Index");
            }

            var novaRez = new Rezervacija(putnik, polazak, "Aktivna");

            rezervacije.Add(novaRez);
            putnik.ListaRezervacija.Add(novaRez);

            polazak.BrojMesta--;
            Data.SavePolasci(polasci, "~/App_Data/polasci.csv");

            HttpContext.Application["polasci"] = polasci;
            HttpContext.Application["rezervacije"] = rezervacije;

            Data.SaveRezervacija(novaRez, "~/App_Data/rezervacije.csv");

            TempData["Message"] = "Uspešno ste rezervisali mesto.";
            return RedirectToAction("Index");
        }

        public ActionResult OtkaziRezervaciju(string rezervacijaId)
        {
            if (Session["putnik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            Putnik putnik = (Putnik)Session["putnik"];
            if (putnik == null)
            {
                return RedirectToAction("Index", "Authentication");
            }

            List<Rezervacija> rezervacije = (List<Rezervacija>)HttpContext.Application["rezervacije"];
            List<Polazak> polasci = (List<Polazak>)HttpContext.Application["polasci"];

            Rezervacija rezervacija = rezervacije.FirstOrDefault(r => r.Id == rezervacijaId && r.Putnik.KorisnickoIme == putnik.KorisnickoIme);

            if (rezervacija == null)
            {
                TempData["Message"] = "Rezervacija ne postoji.";
                return RedirectToAction("SveRezervacije");
            }

            // ne moze se rezervisati, ako je ostalo manje od 24h za rezervaciju
            if ((rezervacija.Polazak.DatumVremePolaska - DateTime.Now).TotalHours < 24)
            {
                TempData["Message"] = "Rezervaciju možete otkazati najkasnije 24h pre polaska.";
                return RedirectToAction("SveRezervacije");
            }

            // otkazivanje rezervacije
            if (rezervacija.Status == "Aktivna")
            {
                rezervacija.Status = "Otkazana";
                rezervacija.Polazak.BrojMesta++;

                Data.SavePolasci(polasci, "~/App_Data/polasci.csv");

                Data.SaveAllRezervacije(rezervacije, "~/App_Data/rezervacije.csv");

                HttpContext.Application["rezervacije"] = rezervacije;
                HttpContext.Application["polasci"] = polasci;

                TempData["Message"] = "Uspešno ste otkazali rezervaciju.";
            }

            return RedirectToAction("SveRezervacije");
        }

        public ActionResult SveRezervacije(string filterPolazak = "", string filterDolazak = "", string filterDatumPolaska = "", string filterDatumDolaska = "", string sortBy = "", string sortOrder = "asc")
        {
            if (Session["putnik"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            Putnik putnik = (Putnik)Session["putnik"];
            if (putnik == null)
            {
                return RedirectToAction("Index", "Authentication");
            }

            List<Rezervacija> rezervacije = ((List<Rezervacija>)HttpContext.Application["rezervacije"])
                                .Where(r => r.Putnik.KorisnickoIme == putnik.KorisnickoIme)
                                .ToList();

            // filtriranje rezervacija putnika
            if (!string.IsNullOrEmpty(filterPolazak))
                rezervacije = rezervacije.Where(r => r.Polazak.MestoPolaska.ToLower().Contains(filterPolazak.ToLower())).ToList();

            if (!string.IsNullOrEmpty(filterDolazak))
                rezervacije = rezervacije.Where(r => r.Polazak.MestoDolaska.ToLower().Contains(filterDolazak.ToLower())).ToList();

            if (!string.IsNullOrEmpty(filterDatumPolaska) && DateTime.TryParse(filterDatumPolaska, out DateTime datumPolaska))
                rezervacije = rezervacije.Where(r => r.Polazak.DatumVremePolaska.Date == datumPolaska.Date).ToList();

            if (!string.IsNullOrEmpty(filterDatumDolaska) && DateTime.TryParse(filterDatumDolaska, out DateTime datumDolaska))
                rezervacije = rezervacije.Where(r => r.Polazak.OcekivanoDatumVremeDolaska.Date == datumDolaska.Date).ToList();

            // sortiranje
            switch (sortBy)
            {
                case "polazak":
                    rezervacije = (sortOrder == "asc") ? rezervacije.OrderBy(r => r.Polazak.DatumVremePolaska).ToList()
                        : rezervacije.OrderByDescending(r => r.Polazak.DatumVremePolaska).ToList();
                    break;
                case "dolazak":
                    rezervacije = (sortOrder == "asc") ? rezervacije.OrderBy(r => r.Polazak.OcekivanoDatumVremeDolaska).ToList()
                        : rezervacije.OrderByDescending(r => r.Polazak.OcekivanoDatumVremeDolaska).ToList();
                    break;
                case "mestoPolaska":
                    rezervacije = (sortOrder == "asc") ? rezervacije.OrderBy(r => r.Polazak.MestoPolaska).ToList()
                        : rezervacije.OrderByDescending(r => r.Polazak.MestoPolaska).ToList();
                    break;
                case "mestoDolaska":
                    rezervacije = (sortOrder == "asc") ? rezervacije.OrderBy(r => r.Polazak.MestoDolaska).ToList()
                        : rezervacije.OrderByDescending(r => r.Polazak.MestoDolaska).ToList();
                    break;
            }

            ViewBag.FilterPolazak = filterPolazak;
            ViewBag.FilterDolazak = filterDolazak;
            ViewBag.FilterDatumPolaska = filterDatumPolaska;
            ViewBag.FilterDatumDolaska = filterDatumDolaska;
            ViewBag.SortBy = sortBy;
            ViewBag.SortOrder = sortOrder;

            return View(rezervacije);
        }
    }
}