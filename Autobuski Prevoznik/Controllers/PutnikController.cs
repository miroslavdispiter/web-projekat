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
            // prosledjujemo Index viewu listu polaska
            List<Polazak> polasci = (List<Polazak>)HttpContext.Application["polasci"];
            return View(polasci);
        }

        public ActionResult Rezervisi(string polazakId)
        {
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

            if (polazak.BrojMesta <= 0)
            {
                TempData["Message"] = "Nema slobodnih mesta za izabrani polazak.";
                return RedirectToAction("Index");
            }

            var novaRez = new Rezervacija(putnik, polazak, "Aktivna");

            rezervacije.Add(novaRez);
            putnik.ListaRezervacija.Add(novaRez);

            polazak.BrojMesta--;
            Data.SavePolasci(polasci, "~/App_Data/polasci.txt");

            HttpContext.Application["polasci"] = polasci;
            HttpContext.Application["rezervacije"] = rezervacije;

            Data.SaveRezervacija(novaRez, "~/App_Data/rezervacije.txt");

            TempData["Message"] = "Uspešno ste rezervisali mesto.";
            return RedirectToAction("Index");
        }

        public ActionResult OtkaziRezervaciju(string rezervacijaId)
        {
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

                Data.SavePolasci(polasci, "~/App_Data/polasci.txt");

                Data.SaveAllRezervacije(rezervacije, "~/App_Data/rezervacije.txt");

                HttpContext.Application["rezervacije"] = rezervacije;
                HttpContext.Application["polasci"] = polasci;

                TempData["Message"] = "Uspešno ste otkazali rezervaciju.";
            }

            return RedirectToAction("SveRezervacije");
        }

        public ActionResult SveRezervacije()
        {
            Putnik putnik = (Putnik)Session["putnik"];
            if (putnik == null)
            {
                return RedirectToAction("Index", "Authentication");
            }

            List<Rezervacija> rezervacije = ((List<Rezervacija>)HttpContext.Application["rezervacije"])
                                            .Where(r => r.Putnik.KorisnickoIme == putnik.KorisnickoIme)
                                            .ToList();

            return View(rezervacije);
        }
    }
}