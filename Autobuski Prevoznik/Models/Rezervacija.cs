using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Autobuski_Prevoznik.Models
{
    public class Rezervacija
    {
        private static int _counter = 0;
        private string _id;
        private Putnik _putnik;
        private Polazak _polazak;
        private string _status;
        private DateTime _datumKreiranja;

        public string Id
        {
            get => _id;
            set => _id = value;
        }

        [Required]
        public Putnik Putnik
        {
            get => _putnik;
            set => _putnik = value;
        }

        [Required]
        public Polazak Polazak
        {
            get => _polazak;
            set => _polazak = value;
        }

        [Required(ErrorMessage = "Status je obavezan.")]
        public string Status
        {
            get => _status;
            set => _status = value;
        }

        public DateTime DatumKreiranja
        {
            get => _datumKreiranja;
            set => _datumKreiranja = value;
        }

        public Rezervacija() { }

        public Rezervacija(Putnik putnik, Polazak polazak, string status)
        {
            _counter++;
            Id = "R" + _counter;
            Putnik = putnik;
            Polazak = polazak;
            Status = status.Trim();
            DatumKreiranja = DateTime.Now;
        }

        public static void SetCounter(int lastId)
        {
            _counter = lastId;
        }
    }
}