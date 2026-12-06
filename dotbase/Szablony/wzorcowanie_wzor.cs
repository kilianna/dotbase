using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DotBase.Szablony
{
    class wzorcowanie_wzor : DocxData
    {

        public enum Typ
        {
            MOC_DAWKI,
            DAWKA,
            EMISJA_POWIERZCHNIOWA,
            SYGNALIZACJA_DAWKI,
            SYGNALIZACJA_MOCY_DAWKI,
        };

        public class Przyrzad
        {
            public string typ;
            public string nrFabryczny;
            public string inneNastawy;
            public string sondaTyp;
            public string sondaNrFabryczny;
            public string napiecieZasilaniaSondy;
        };

        public class Warunki
        {
            public string cisnienie;
            public string temperatura;
            public string wilgotnosc;
        };

        public class EmisjaPow
        {
            public string podstawka;
            public string odleglZrSonda;
            public string wspKorekcyjny;
            public string wspolKalibracyjny;
            public string niepWspolKalibracyjnego;
            public string popWspolKalibracyjny;
            public string zakres;
            public string idZrodla;
            public double emisjaPowierzchniowa;
            public Szablon.Row_zrodla_powierzchniowe zrodlo;
            public Szablon.Row_Atesty_zrodel atestZrodla;
        };

        public class Dawka
        {
            public string wspolczynnik;
            public string niepWspolczynnika;
        };

        public class SygnalizacjaDawkiWynik
        {
            public string wartoscWzorcowa;
            public string wartosc;
            public string niepewnosc;
            public string wspolczynnik;
            public string niepewnoscWspolczynnika;
        };

        public class SygnalizacjaDawki
        {
            public string data;
            public string odleglosc;
            public string zrodlo;
            public string jednostka;
            public List<SygnalizacjaDawkiWynik> wyniki = new List<SygnalizacjaDawkiWynik>();
        };

        public class SygnalizacjaMocyDawkiWynik
        {
            public string prog;
            public string wartosc;
            public string niepewnosc;
            public string wspolczynnik;
            public string niepewnoscWspolczynnika;
        };

        public class SygnalizacjaMocyDawki
        {
            public bool opis;
            public string uwagiWzorcowe;
            public string jednostka;
            public string numerFormularza;
            public List<SygnalizacjaMocyDawkiWynik> wyniki = new List<SygnalizacjaMocyDawkiWynik>();
        };

        public Typ typ;
        public string jednostka;
        public string wielkoscFizyczna;
        public string tlo;
        public string zakres;
        public bool dolaczZakres;
        public string nrKarty;
        public string nrArkusza;
        public DateTime data;
        public Przyrzad przyrzad = new Przyrzad();
        public Warunki warunki = new Warunki();
        public string sprawdzil;
        public string wykonal;
        public DataGridViewRowCollection tabela;
        public string uwagi;
        public string znakSprawy;
        public Szablon.Row_Karta_przyjecia kartaPrzyjecia;
        public Szablon.Row_Zlecenia zlecenie;
        public Szablon.Row_Zleceniodawca zleceniodawca;
        public Szablon.Row_Sondy sonda;
        public Szablon.Row_Metody[] metody;
        public DataGridViewRowCollection obliczone;
        public EmisjaPow emisjaPow = new EmisjaPow();
        public Dawka dawka = new Dawka();
        public SygnalizacjaDawki sygnalizacjaDawki = new SygnalizacjaDawki();
        public SygnalizacjaMocyDawki sygnalizacjaMocyDawki = new SygnalizacjaMocyDawki();

        protected override string FileName
        {
            get
            {
                switch (typ)
                {
                    case Typ.EMISJA_POWIERZCHNIOWA:
                        return String.Format(@"..\Wyniki\Protokoly\Skazenia\{0}\{1}WynikSkazenia{2}s.docx", DirGroup(nrKarty), nrKarty, nrArkusza);
                    case Typ.MOC_DAWKI:
                        return String.Format(@"..\Wyniki\Protokoly\MocDawki\{0}\{1}MocDawki{2}c.docx", DirGroup(nrKarty), nrKarty, nrArkusza);
                    case Typ.DAWKA:
                        return String.Format(@"..\Wyniki\Protokoly\Dawka\{0}\{1}Dawka{2}c.docx", DirGroup(nrKarty), nrKarty, nrArkusza);
                    case Typ.SYGNALIZACJA_DAWKI:
                        return String.Format(@"..\Wyniki\Protokoly\SygnalizacjaDawki\{0}\{1}SygnalizacjaDawki{2}c.docx", DirGroup(nrKarty), nrKarty, nrArkusza);
                    case Typ.SYGNALIZACJA_MOCY_DAWKI:
                        return String.Format(@"..\Wyniki\Protokoly\SygnalizacjaMocyDawki\{0}\{1}SygnalizacjaMocyDawki{2}c.docx", DirGroup(nrKarty), nrKarty, nrArkusza);
                    default:
                        throw new ApplicationException("Internal error");
                }
            }
        }

        protected override bool PreProcess(IWin32Window owner)
        {
            kartaPrzyjecia = baza.Karta_przyjecia.SELECT().WHERE().ID_karty(Int32.Parse(nrKarty)).GET_ONE();
            int idZlecenia = kartaPrzyjecia.ID_zlecenia ?? -1;
            zlecenie = baza.Zlecenia.SELECT().WHERE().ID_zlecenia(idZlecenia).GET_ONE();
            int idZleceniodawcy = zlecenie.ID_zleceniodawcy ?? -1;
            zleceniodawca = baza.Zleceniodawca.SELECT().WHERE().ID_zleceniodawcy(idZleceniodawcy).GET_ONE();
            znakSprawy = String.Format("NLW.4851.{0}.{1}.W", idZlecenia, zlecenie.Data_przyjecia.Value.Year);

            var sondy = baza.Sondy.SELECT()
                .WHERE()
                    .ID_dozymetru(kartaPrzyjecia.ID_dozymetru)
                    .Typ(przyrzad.sondaTyp)
                    .Nr_fabryczny(przyrzad.sondaNrFabryczny)
                .GET();

            if (sondy.Length != 1)
            {
                MyMessageBox.Show(owner, "Nie znaleziono wybranej sondy", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sonda = sondy[0];

            metody = baza.Metody.SELECT().GET();

            if (typ == Typ.EMISJA_POWIERZCHNIOWA && emisjaPow != null)
            {
                emisjaPow.zrodlo = baza.zrodla_powierzchniowe
                    .SELECT()
                    .WHERE().Id_zrodla(Int32.Parse(emisjaPow.idZrodla))
                    .GET_ONE();

                emisjaPow.atestZrodla = baza.Atesty_zrodel
                    .SELECT()
                    .WHERE().ID_zrodla(Int16.Parse(emisjaPow.idZrodla))
                    .ORDER_BY().Data_wzorcowania(Order.DESC)
                    .GET_FIRST();

                emisjaPow.emisjaPowierzchniowa = emisjaPow.atestZrodla.Emisja_powierzchniowa ?? -1;
                var czasTimeSpan = data - (emisjaPow.atestZrodla.Data_wzorcowania ?? data);
                double czas = czasTimeSpan.Days;
                double czasPolowicznegoRozpadu = emisjaPow.zrodlo.Czas_polowicznego_rozpadu ?? Double.PositiveInfinity;
                emisjaPow.emisjaPowierzchniowa *= Math.Exp(-czas / 365.25 * Math.Log(2.0) / czasPolowicznegoRozpadu);
            }

            return true;
        }
    }
}
