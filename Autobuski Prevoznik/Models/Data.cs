using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;

namespace Autobuski_Prevoznik.Models
{
    public class Data
    {
        public static List<Putnik> ReadPutnici(string path)
        {
            List<Putnik> putnici = new List<Putnik>();
            path = HostingEnvironment.MapPath(path);

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] tokens = line.Split(';');
                    Putnik p = new Putnik(
                        tokens[0],
                        tokens[1],
                        tokens[2],
                        tokens[3],
                        tokens[4],
                        DateTime.ParseExact(tokens[5], "dd/MM/yyyy", null),
                        tokens[6],
                        tokens[7]
                    );
                    putnici.Add(p);
                }
            }

            return putnici;
        }

        public static void SavePutnik(Putnik putnik, string path)
        {
            path = HostingEnvironment.MapPath(path);
            string line = string.Join(";",
                putnik.KorisnickoIme,
                putnik.Sifra,
                putnik.JMBG,
                putnik.Ime,
                putnik.Prezime,
                putnik.DatumRodjenja.ToString("dd/MM/yyyy"),
                putnik.Email,
                putnik.BrojPasosa
            );
            File.AppendAllText(path, line + Environment.NewLine);
        }

        public static List<Sluzbenik> ReadSluzbenici(string path)
        {
            List<Sluzbenik> sluzbenici = new List<Sluzbenik>();
            path = HostingEnvironment.MapPath(path);

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] tokens = line.Split(';');
                    bool blokiran = false;
                    if (tokens.Length > 7)
                        blokiran = bool.Parse(tokens[7]);
                    Sluzbenik s = new Sluzbenik(
                        tokens[0],
                        tokens[1],
                        tokens[2],
                        tokens[3],
                        tokens[4],
                        DateTime.ParseExact(tokens[5], "dd/MM/yyyy", null),
                        tokens[6],
                        blokiran
                    );
                    sluzbenici.Add(s);
                }
            }

            return sluzbenici;
        }

        public static void SaveSluzbenik(Sluzbenik sluzbenik, string path)
        {
            path = HostingEnvironment.MapPath(path);
            string line = string.Join(";",
                sluzbenik.KorisnickoIme,
                sluzbenik.Sifra,
                sluzbenik.JMBG,
                sluzbenik.Ime,
                sluzbenik.Prezime,
                sluzbenik.DatumRodjenja.ToString("dd/MM/yyyy"),
                sluzbenik.Email,
                sluzbenik.Blokiran
            );
            File.AppendAllText(path, line + Environment.NewLine);
        }

        public static void SaveAllSluzbenici(List<Sluzbenik> sluzbenici, string path)
        {
            path = HostingEnvironment.MapPath(path);

            List<string> lines = sluzbenici.Select(s => string.Join(";",
                s.KorisnickoIme,
                s.Sifra,
                s.JMBG,
                s.Ime,
                s.Prezime,
                s.DatumRodjenja.ToString("dd/MM/yyyy"),
                s.Email,
                s.Blokiran
            )).ToList();

            File.WriteAllLines(path, lines);
        }

        public static List<Administrator> ReadAdministratori(string path)
        {
            List<Administrator> administratori = new List<Administrator>();
            path = HostingEnvironment.MapPath(path);

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] tokens = line.Split(';');
                    Administrator a = new Administrator(
                        tokens[0],
                        tokens[1],
                        tokens[2],
                        tokens[3],
                        DateTime.ParseExact(tokens[4], "dd/MM/yyyy", null)
                    );
                    administratori.Add(a);
                }
            }

            return administratori;
        }

        public static List<Polazak> ReadPolasci(string path)
        {
            List<Polazak> polasci = new List<Polazak>();
            path = HostingEnvironment.MapPath(path);

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                int maxId = 0;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] tokens = line.Split(';');
                    Polazak p = new Polazak(
                        tokens[0],
                        DateTime.ParseExact(tokens[1], "dd/MM/yyyy HH:mm", null),
                        DateTime.ParseExact(tokens[2], "dd/MM/yyyy HH:mm", null),
                        tokens[3],
                        tokens[4],
                        int.Parse(tokens[5])
                    );
                    polasci.Add(p);

                    int broj = int.Parse(p.Id.Substring(1));
                    if (broj > maxId)
                    {
                        maxId = broj;
                    }
                }
                Polazak.SetCounter(maxId);
            }

            return polasci;
        }

        public static void SavePolasci(List<Polazak> polasci, string path)
        {
            path = HostingEnvironment.MapPath(path);
            List<string> lines = new List<string>();

            foreach (var p in polasci)
            {
                string line = string.Join(";",
                    p.Id,
                    p.DatumVremePolaska.ToString("dd/MM/yyyy HH:mm"),
                    p.OcekivanoDatumVremeDolaska.ToString("dd/MM/yyyy HH:mm"),
                    p.MestoPolaska,
                    p.MestoDolaska,
                    p.BrojMesta
                );
                lines.Add(line);
            }
            File.WriteAllLines(path, lines);
        }

        public static List<Rezervacija> ReadRezervacije(string path, List<Putnik> putnici, List<Polazak> polasci)
        {
            List<Rezervacija> rezervacije = new List<Rezervacija>();
            path = HostingEnvironment.MapPath(path);

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                int maxId = 0;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] tokens = line.Split(';');
                    Putnik putnik = putnici.FirstOrDefault(p => p.KorisnickoIme == tokens[1]);
                    Polazak polazak = polasci.FirstOrDefault(p => p.Id == tokens[2]);

                    Rezervacija r = new Rezervacija
                    {
                        Id = tokens[0],
                        Putnik = putnik,
                        Polazak = polazak,
                        Status = tokens[3].Trim(),
                        DatumKreiranja = DateTime.ParseExact(tokens[4], "dd/MM/yyyy HH:mm", null)
                    };
                    rezervacije.Add(r);

                    int broj = int.Parse(r.Id.Substring(1));
                    if (broj > maxId)
                    {
                        maxId = broj;
                    }
                }
                Rezervacija.SetCounter(maxId);
            }
            return rezervacije;
        }

        public static void SaveRezervacija(Rezervacija rezervacija, string path)
        {
            path = HostingEnvironment.MapPath(path);
            string line = string.Join(";",
                rezervacija.Id,
                rezervacija.Putnik.KorisnickoIme,
                rezervacija.Polazak.Id,
                rezervacija.Status,
                rezervacija.DatumKreiranja.ToString("dd/MM/yyyy HH:mm")
            );
            File.AppendAllText(path, line + Environment.NewLine);
        }

        public static void SaveAllRezervacije(List<Rezervacija> rezervacije, string path)
        {
            path = HostingEnvironment.MapPath(path);

            List<string> lines = rezervacije.Select(r => string.Join(";",
                r.Id,
                r.Putnik.KorisnickoIme,
                r.Polazak.Id,
                r.Status,
                r.DatumKreiranja.ToString("dd/MM/yyyy HH:mm")
            )).ToList();

            File.WriteAllLines(path, lines);
        }
    }
}