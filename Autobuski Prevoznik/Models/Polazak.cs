using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Autobuski_Prevoznik.Models
{
    public class Polazak
    {
        private static int _counter = 0;
        private string _id;
        private DateTime _datumVremePolaska;
        private DateTime _ocekivanoDatumVremeDolaska;
        private string _mestoPolaska;
        private string _mestoDolaska;
        private int _brojMesta;

        public string Id
        {
            get => _id;
            set => _id = value;
        }

        [Required(ErrorMessage = "Datum polaska je obavezan.")]
        [DataType(DataType.DateTime, ErrorMessage = "Unesite validan datum i vreme.")]
        public DateTime DatumVremePolaska
        {
            get => _datumVremePolaska;
            set => _datumVremePolaska = value;
        }

        [Required(ErrorMessage = "Datum dolaska je obavezan.")]
        [DataType(DataType.DateTime, ErrorMessage = "Unesite validan datum i vreme.")]
        public DateTime OcekivanoDatumVremeDolaska
        {
            get => _ocekivanoDatumVremeDolaska;
            set => _ocekivanoDatumVremeDolaska = value;
        }

        [Required(ErrorMessage = "Mesto polaska je obavezno.")]
        public string MestoPolaska
        {
            get => _mestoPolaska;
            set => _mestoPolaska = value;
        }

        [Required(ErrorMessage = "Mesto dolaska je obavezno.")]
        public string MestoDolaska
        {
            get => _mestoDolaska;
            set => _mestoDolaska = value;
        }

        [Range(1, 200, ErrorMessage = "Broj mesta mora biti bar 1.")]
        public int BrojMesta
        {
            get => _brojMesta;
            set => _brojMesta = value;
        }

        public Polazak() { }

        public Polazak(string id, DateTime datumVremePolaska, DateTime ocekivanoDatumVremeDolaska, string mestoPolaska, string mestoDolaska, int brojMesta)
        {
            _counter++;
            Id = "P" + _counter;
            DatumVremePolaska = datumVremePolaska;
            OcekivanoDatumVremeDolaska = ocekivanoDatumVremeDolaska;
            MestoPolaska = mestoPolaska;
            MestoDolaska = mestoDolaska;
            BrojMesta = brojMesta;
        }

        public static void SetCounter(int lastId)
        {
            _counter = lastId;
        }
    }
}