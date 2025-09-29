using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Autobuski_Prevoznik.Models
{
    public class Putnik
    {
        private string _korisnickoIme;
        private string _sifra;
        private string _jmbg;
        private string _ime;
        private string _prezime;
        private DateTime _datumRodjenja;
        private string _email;
        private string _brojPasosa;
        private List<Rezervacija> _listaRezervacija;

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

        public string BrojPasosa
        {
            get => _brojPasosa;
            set => _brojPasosa = value;
        }

        public List<Rezervacija> ListaRezervacija
        {
            get => _listaRezervacija;
            set => _listaRezervacija = value;
        }

        public Putnik()
        {
            _listaRezervacija = new List<Rezervacija>();
        }

        public Putnik(string korisnickoIme, string sifra, string jmbg, string ime, string prezime, DateTime datumRodjenja, string email, string brojPasosa)
        {
            KorisnickoIme = korisnickoIme;
            Sifra = sifra;
            JMBG = jmbg;
            Ime = ime;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
            Email = email;
            BrojPasosa = brojPasosa;
            ListaRezervacija = new List<Rezervacija>();
        }

    }
}