using Autobuski_Prevoznik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Autobuski_Prevoznik.Controllers
{
    public class AdministratorController : Controller
    {
        // GET: Administrator
        public ActionResult Index()
        {
            List<Sluzbenik> sluzbenici = (List<Sluzbenik>)HttpContext.Application["sluzbenici"];
            return View(sluzbenici);
        }

        public ActionResult KreirajSluzbenika()
        {
            return View();
        }

        [HttpPost]
        public ActionResult KreirajSluzbenika(string korisnickoIme, string sifra, string jmbg, string ime, string prezime, string datumRodjenja, string email)
        {
            List<Sluzbenik> sluzbenici = (List<Sluzbenik>)HttpContext.Application["sluzbenici"];

            // korisnicko ime, adresa, email, jmbg - jedinstveni
            if (sluzbenici.Any(s => s.KorisnickoIme == korisnickoIme))
            {
                ViewBag.Message = "Korisnicko ime vec postoji.";
                return View();
            }
            if (sluzbenici.Any(s => s.JMBG == jmbg))
            {
                ViewBag.Message = "JMBG vec postoji.";
                return View();
            }
            if (sluzbenici.Any(s => s.Email == email))
            {
                ViewBag.Message = "Email vec postoji.";
                return View();
            }

            if (jmbg.Length != 13 || !jmbg.All(char.IsDigit))
            {
                ViewBag.Message = "JMBG mora biti tacno 13 cifafa.";
                return View();
            }

            Sluzbenik noviSluzbenik = new Sluzbenik(korisnickoIme, sifra, jmbg, ime, prezime, DateTime.ParseExact(datumRodjenja, "dd/MM/yyyy", null), email);

            sluzbenici.Add(noviSluzbenik);
            Data.SaveSluzbenik(noviSluzbenik, "~/App_Data/sluzbenici.csv");
            HttpContext.Application["sluzbenici"] = sluzbenici;

            TempData["Message"] = "Sluzbenik uspesno dodat.";
            return RedirectToAction("Index");
        }

        public ActionResult AzurirajSluzbenika(string korisnickoIme)
        {
            List<Sluzbenik> sluzbenici = (List<Sluzbenik>)HttpContext.Application["sluzbenici"];
            Sluzbenik sluzbenik = sluzbenici.FirstOrDefault(s => s.KorisnickoIme == korisnickoIme);

            if (sluzbenik == null)
            {
                TempData["Message"] = "Sluzbenik ne postoji.";
                return RedirectToAction("Index");
            }

            return View(sluzbenik);
        }

        [HttpPost]
        public ActionResult AzurirajSluzbenika(string korisnickoIme, string sifra, string ime, string prezime, string datumRodjenja, string email)
        {
            List<Sluzbenik> sluzbenici = (List<Sluzbenik>)HttpContext.Application["sluzbenici"];
            Sluzbenik sluzbenik = sluzbenici.FirstOrDefault(s => s.KorisnickoIme == korisnickoIme);

            if (sluzbenik == null)
            {
                TempData["Message"] = "Sluzbenik ne postoji.";
                return RedirectToAction("Index");
            }

            // jedinstven email
            if (sluzbenici.Any(s => s.Email == email && s.KorisnickoIme != korisnickoIme))
            {
                ViewBag.Message = "Email je vec zauzet.";
                return View(sluzbenik);
            }

            sluzbenik.Sifra = sifra;
            sluzbenik.Ime = ime;
            sluzbenik.Prezime = prezime;
            sluzbenik.DatumRodjenja = DateTime.ParseExact(datumRodjenja, "dd/MM/yyyy", null);
            sluzbenik.Email = email;

            Data.SaveAllSluzbenici(sluzbenici, "~/App_Data/sluzbenici.csv");
            HttpContext.Application["sluzbenici"] = sluzbenici;

            TempData["Message"] = "Sluzbenik uspesno azuriran.";
            return RedirectToAction("Index");
        }

        public ActionResult BlokirajSluzbenika(string korisnickoIme)
        {
            List<Sluzbenik> sluzbenici = (List<Sluzbenik>)HttpContext.Application["sluzbenici"];
            Sluzbenik sluzbenik = sluzbenici.FirstOrDefault(s => s.KorisnickoIme == korisnickoIme);

            if (sluzbenik == null)
            {
                TempData["Message"] = "Sluzbenik ne postoji.";
                return RedirectToAction("Index");
            }

            sluzbenik.Blokiran = true;

            Data.SaveAllSluzbenici(sluzbenici, "~/App_Data/sluzbenici.csv");
            HttpContext.Application["sluzbenici"] = sluzbenici;

            TempData["Message"] = $"Sluzbenik {korisnickoIme} je uspesno blokiran.";
            return RedirectToAction("Index");
        }
    }
}