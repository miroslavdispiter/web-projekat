using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Autobuski_Prevoznik.Models
{
    public class Administrator
    {
        private string _korisnickoIme;
        private string _sifra;
        private string _ime;
        private string _prezime;
        private DateTime _datumRodjenja;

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