using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Autobuski_Prevoznik.Models
{
    public class Administrator
    {
        private string _korisnickoIme;
        private string _sifra;
        private string _ime;
        private string _prezime;
        private DateTime _datumRodjenja;

        public string KorisnickoIme
        {
            get => _korisnickoIme;
            set => _korisnickoIme = value;
        }

        public string Sifra
        {
            get => _sifra;
            set => _sifra = value;
        }

        public string Ime
        {
            get => _ime;
            set => _ime = value;
        }

        public string Prezime
        {
            get => _prezime;
            set => _prezime = value;
        }

        public DateTime DatumRodjenja
        {
            get => _datumRodjenja;
            set => _datumRodjenja = value;
        }

        public Administrator() { }

        public Administrator(string korisnickoIme, string sifra, string ime, string prezime, DateTime datumRodjenja)
        {
            KorisnickoIme = korisnickoIme;
            Sifra = sifra;
            Ime = ime;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
        }
    }
}