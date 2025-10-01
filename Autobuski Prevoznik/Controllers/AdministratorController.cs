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
        public ActionResult Index(string filterIme = "", string filterPrezime = "", string filterJmbg = "", string filterEmail = "", string filterDatumRodjenja = "", string sortBy = "", string sortOrder = "asc")
        {
            // autorizacija
            if (Session["admin"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            List<Sluzbenik> sluzbenici = (List<Sluzbenik>)HttpContext.Application["sluzbenici"];

            // filtriranje
            if (!string.IsNullOrEmpty(filterIme))
                sluzbenici = sluzbenici.Where(s => s.Ime.ToLower().Contains(filterIme.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterPrezime))
                sluzbenici = sluzbenici.Where(s => s.Prezime.ToLower().Contains(filterPrezime.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterJmbg))
                sluzbenici = sluzbenici.Where(s => s.JMBG.Contains(filterJmbg)).ToList();
            if (!string.IsNullOrEmpty(filterEmail))
                sluzbenici = sluzbenici.Where(s => s.Email.ToLower().Contains(filterEmail.ToLower())).ToList();
            if (!string.IsNullOrEmpty(filterDatumRodjenja) && DateTime.TryParse(filterDatumRodjenja, out DateTime datumFilter))
                sluzbenici = sluzbenici.Where(s => s.DatumRodjenja.Date == datumFilter.Date).ToList();

            // sortiranje
            switch (sortBy)
            {
                case "ime":
                    sluzbenici = (sortOrder == "asc") ? sluzbenici.OrderBy(s => s.Ime).ToList()
                                                      : sluzbenici.OrderByDescending(s => s.Ime).ToList();
                    break;
                case "prezime":
                    sluzbenici = (sortOrder == "asc") ? sluzbenici.OrderBy(s => s.Prezime).ToList()
                                                      : sluzbenici.OrderByDescending(s => s.Prezime).ToList();
                    break;
                case "jmbg":
                    sluzbenici = (sortOrder == "asc") ? sluzbenici.OrderBy(s => s.JMBG).ToList()
                                                      : sluzbenici.OrderByDescending(s => s.JMBG).ToList();
                    break;
                case "datum":
                    sluzbenici = (sortOrder == "asc") ? sluzbenici.OrderBy(s => s.DatumRodjenja).ToList()
                                                      : sluzbenici.OrderByDescending(s => s.DatumRodjenja).ToList();
                    break;
                case "email":
                    sluzbenici = (sortOrder == "asc") ? sluzbenici.OrderBy(s => s.Email).ToList()
                                                      : sluzbenici.OrderByDescending(s => s.Email).ToList();
                    break;
            }

            ViewBag.SortBy = sortBy;
            ViewBag.SortOrder = sortOrder;

            ViewBag.FilterIme = filterIme;
            ViewBag.FilterPrezime = filterPrezime;
            ViewBag.FilterJmbg = filterJmbg;
            ViewBag.FilterEmail = filterEmail;
            ViewBag.FilterDatumRodjenja = filterDatumRodjenja;

            return View(sluzbenici);
        }

        public ActionResult KreirajSluzbenika()
        {
            if (Session["admin"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

            return View();
        }

        [HttpPost]
        public ActionResult KreirajSluzbenika(string korisnickoIme, string sifra, string jmbg, string ime, string prezime, string datumRodjenja, string email)
        {
            if (Session["admin"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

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

            if (!DateTime.TryParseExact(datumRodjenja, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedRodjenje))
            {
                ViewBag.Message = "Datum rođenja nije ispravan (koristi dd/MM/yyyy).";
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
            if (Session["admin"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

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
            if (Session["admin"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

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

            if (!DateTime.TryParseExact(datumRodjenja, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedRodjenje))
            {
                ViewBag.Message = "Datum rođenja nije ispravan (koristi dd/MM/yyyy).";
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
            if (Session["admin"] == null)
                return View("~/Views/Shared/Unauthorized.cshtml");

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