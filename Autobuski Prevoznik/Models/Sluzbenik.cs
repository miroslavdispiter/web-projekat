using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Autobuski_Prevoznik.Models
{
    public class Sluzbenik
    {
        private string _korisnickoIme;
        private string _sifra;
        private string _jmbg;
        private string _ime;
        private string _prezime;
        private DateTime _datumRodjenja;
        private string _email;
        private bool _blokiran;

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

        public string JMBG
        {
            get => _jmbg;
            set => _jmbg = value;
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

        public string Email
        {
            get => _email;
            set => _email = value;
        }

        public bool Blokiran
        {
            get => _blokiran;
            set => _blokiran = value;
        }

        public Sluzbenik() { }

        public Sluzbenik(string korisnickoIme, string sifra, string jmbg, string ime, string prezime, DateTime datumRodjenja, string email, bool blokiran = false)
        {
            KorisnickoIme = korisnickoIme;
            Sifra = sifra;
            JMBG = jmbg;
            Ime = ime;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
            Email = email;
            Blokiran = blokiran;
        }
    }
}