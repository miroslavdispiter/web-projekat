using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

        [Required(ErrorMessage = "Korisnicko ime je obavezno.")]
        [StringLength(20, ErrorMessage = "Korisnicko ime moze imati najvise 20 karaktera.")]
        public string KorisnickoIme
        {
            get => _korisnickoIme;
            set => _korisnickoIme = value;
        }

        [Required(ErrorMessage = "Sifra je obavezna.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Sifra mora imati najmanje 6 karaktera.")]
        public string Sifra
        {
            get => _sifra;
            set => _sifra = value;
        }

        [Required(ErrorMessage = "JMBG je obavezan.")]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "JMBG mora imati tacno 13 cifara.")]
        public string JMBG
        {
            get => _jmbg;
            set => _jmbg = value;
        }

        [Required(ErrorMessage = "Ime je obavezno.")]
        [RegularExpression(@"^[A-ZŠĐČĆŽ][a-zšđčćž]+$", ErrorMessage = "Ime mora poceti velikim slovom.")]
        public string Ime
        {
            get => _ime;
            set => _ime = value;
        }

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [RegularExpression(@"^[A-ZŠĐČĆŽ][a-zšđčćž]+$", ErrorMessage = "Prezime mora poceti velikim slovom.")]
        public string Prezime
        {
            get => _prezime;
            set => _prezime = value;
        }

        [Required(ErrorMessage = "Datum rodjenja je obavezan.")]
        [DataType(DataType.Date, ErrorMessage = "Unesite validan datum.")]
        public DateTime DatumRodjenja
        {
            get => _datumRodjenja;
            set => _datumRodjenja = value;
        }

        [Required(ErrorMessage = "Email je obavezan.")]
        [EmailAddress(ErrorMessage = "Format email adrese nije validan.")]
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