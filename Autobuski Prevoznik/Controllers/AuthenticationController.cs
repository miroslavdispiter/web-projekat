using Autobuski_Prevoznik.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Autobuski_Prevoznik.Controllers
{
    public class AuthenticationController : Controller
    {
        // GET: Authentication
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string korisnickoIme, string sifra, string jmbg, string ime, string prezime, string datumRodjenja, string email, string brojPasosa)
        {
            List<Putnik> putnici = (List<Putnik>)HttpContext.Application["putnici"];

            // ako postoji vec neki putnik sa istim username, odbiti registraciju
            if (putnici.Any(p => p.KorisnickoIme == korisnickoIme))
            {
                ViewBag.Message = "Putnik sa unetim korisnickim imenom vec postoji.";

                return View();
            }

            // provera da li je jmbg u ispravnom formatu
            if (jmbg.Length != 13 || !jmbg.All(char.IsDigit))
            {
                ViewBag.Message = "JMBG mora biti tacno 13 brojeva.";

                return View();
            }

            // validacija formata datuma
            if (!DateTime.TryParseExact(datumRodjenja, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedDatumRodjenja))
            {
                ViewBag.Message = "Datum rođenja nije u ispravnom formatu (koristite dd/MM/yyyy).";
                return View();
            }

            // ako je prosla validacija, kreiranje novog putnika
            Putnik registrovanPutnik = new Putnik(korisnickoIme, sifra, jmbg, ime, prezime, DateTime.ParseExact(datumRodjenja, "dd/MM/yyyy", null), email, brojPasosa);
            
            putnici.Add(registrovanPutnik);
            Data.SavePutnik(registrovanPutnik, "~/App_Data/putnici.csv");
            HttpContext.Application["putnici"] = putnici;

            Session["putnik"] = registrovanPutnik;

            return RedirectToAction("Index", "Putnik");
        }

        [HttpPost]
        public ActionResult Login(string korisnickoIme, string sifra)
        {
            List<Putnik> putnici = (List<Putnik>)HttpContext.Application["putnici"];
            List<Sluzbenik> sluzbenici = (List<Sluzbenik>)HttpContext.Application["sluzbenici"];
            List<Administrator> administratori = (List<Administrator>)HttpContext.Application["administratori"];

            // provera podudaranja login podataka sa podacima iz .txt fajlova
            
            Putnik putnik = putnici.FirstOrDefault(p => p.KorisnickoIme == korisnickoIme && p.Sifra == sifra);
            if (putnik != null)
            {
                Session["putnik"] = putnik;
                return RedirectToAction("Index", "Putnik");
            }

            Sluzbenik sluzbenik = sluzbenici.FirstOrDefault(s => s.KorisnickoIme == korisnickoIme && s.Sifra == sifra);
            if (sluzbenik != null)
            {
                if (sluzbenik.Blokiran)
                {
                    ViewBag.Message = "Vas nalog je blokiran.";
                    return View("Index");
                }

                Session["sluzbenik"] = sluzbenik;
                return RedirectToAction("Index", "Sluzbenik");
            }

            Administrator admin = administratori.FirstOrDefault(a => a.KorisnickoIme == korisnickoIme && a.Sifra == sifra);
            if (admin != null)
            {
                Session["admin"] = admin;
                return RedirectToAction("Index", "Administrator");
            }

            ViewBag.Message = "Pogresno korisnicko ime ili sifra.";
            return View("Index");
        }

        public ActionResult Logout()
        {
            Session["putnik"] = null;
            Session["sluzbenik"] = null;
            Session["admin"] = null;

            return RedirectToAction("Index");
        }
    }
}