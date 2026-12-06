using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Narzedzia;

namespace DotBase
{
    public partial class WzorcowanieSygnalizacjaDawkiForm : Form
    {
        private const string SYGNALIZACJA_DAWKI = "sd";
        private WzorcowanieSygDawki _WzorcowanieSygDawki;
        DocumentationPathsLoader _DocumentationPathsLoader = new DocumentationPathsLoader();

        //---------------------------------------------------------------
        public WzorcowanieSygnalizacjaDawkiForm(int idKarty)
        //---------------------------------------------------------------
        {
            InitializeComponent();
            
            _WzorcowanieSygDawki = new WzorcowanieSygDawki(idKarty, SYGNALIZACJA_DAWKI);

            typSondyCombo.SelectedIndexChanged += new System.EventHandler(typSondyCombo_SelectedIndexChanged);
            numerFabrycznySondyCombo.SelectedIndexChanged += new System.EventHandler(numerFabrycznySondyCombo_SelectedIndexChanged);

            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(ZamykanieOkna);

            wykonalText.Text = Properties.Settings.Default.Wykonal;
            sprawdzilText.Text = Properties.Settings.Default.Sprawdzil;
        }

        //---------------------------------------------------------------
        private void obliczBtn_Click(object sender, EventArgs e)
        //---------------------------------------------------------------
        {
            LiczCzasWzorcowy();
        }

        //---------------------------------------------------------------
        private bool PrzygotujDaneDoZapisu(bool NadpisywanieStarychDanych)
        //---------------------------------------------------------------
        {
            if (false == SprawdzPoprawnoscDanych())
                return false;

            if (false == _WzorcowanieSygDawki.PrzygotujDaneOgolneDoZapisu(numerKartyText.Text, numerArkuszaText.Text, dataWzorcowaniaDateTime.Value, NadpisywanieStarychDanych))
            {
                MyMessageBox.Show("Dane ogólne są błędne.", "Uwaga");
                return false;
            }

            if (false == _WzorcowanieSygDawki.PrzygotujDanePrzyrzaduDoZapisu(typDozymetruText.Text, numerFabrycznyDozymetruText.Text, napiecieZasilaniaSondyText.Text, inneNastawyText.Text, typSondyCombo.Text, numerFabrycznySondyCombo.Text))
            {
                MyMessageBox.Show("Dane przyrządu są błędne.", "Uwaga");
                return false;
            }

            if (false == _WzorcowanieSygDawki.PrzygotujDaneWarunkowDoZapisu(cisnienieText.Text, temperaturaText.Text, wilgotnoscText.Text, uwagiText.Text))
            {
                MyMessageBox.Show("Dane warunków są błędne.", "Uwaga");
                return false;
            }

            if (false == _WzorcowanieSygDawki.PrzygotujDaneWzorcowoPomiaroweDoZapisu(ref wynikiWzorcowaniaDataGrid, protokolCombo.Text, zrodloText.Text, odlegloscText.Text, jednostkaCombo.Text))
            {
                MyMessageBox.Show("Dane wzorcowo-pomiarowe są błędne.", "Uwaga");
                return false;
            }

            if (false == _WzorcowanieSygDawki.PrzygotujDaneProtokolowDoZapisu(wykonalText.Text, sprawdzilText.Text, dolaczDoSwiadectwaCheck.Checked))
            {
                MyMessageBox.Show("Dane współczynników są błędne.", "Uwaga");
                return false;
            }

            return true;
        }

        //---------------------------------------------------------------
        void typSondyCombo_SelectedIndexChanged(Object sender, EventArgs args)
        //---------------------------------------------------------------
        {
            numerFabrycznySondyCombo.SelectedIndex = typSondyCombo.SelectedIndex;
        }

        //---------------------------------------------------------------
        void numerFabrycznySondyCombo_SelectedIndexChanged(Object sender, EventArgs args)
        //---------------------------------------------------------------
        {
            typSondyCombo.SelectedIndex = numerFabrycznySondyCombo.SelectedIndex;
        }

        //---------------------------------------------------------------
        private void protokolCombo_SelectedIndexChanged(object sender, EventArgs e)
        //---------------------------------------------------------------
        {
            LiczCzasWzorcowy();
        }

        //---------------------------------------------------------------
        private void jednostkaCombo_SelectedIndexChanged(object sender, EventArgs e)
        //---------------------------------------------------------------
        {
            LiczCzasWzorcowy();
        }

        //---------------------------------------------------------------
        private void CzyscOkno()
        //---------------------------------------------------------------
        {
            inneNastawyText.Text = napiecieZasilaniaSondyText.Text = "nie dotyczy";
            typSondyCombo.Text = numerFabrycznySondyCombo.Text = "";
            cisnienieText.Text = temperaturaText.Text = wilgotnoscText.Text = "0";
            uwagiText.Text = "brak";
            odlegloscText.Text = zrodloText.Text = "0";
            protokolCombo.Text = jednostkaCombo.Text = "";
            wynikiWzorcowaniaDataGrid.Rows.Clear();
            wykonalText.Clear();
            sprawdzilText.Text = "P. Bilski";
            dolaczDoSwiadectwaCheck.Checked = true;

            wykonalText.Text = Properties.Settings.Default.Wykonal;
            sprawdzilText.Text = Properties.Settings.Default.Sprawdzil;
        }

        //---------------------------------------------------------------
        public bool Inicjalizuj()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.Inicjalizuj())
            {
                numerKartyText.Text = _WzorcowanieSygDawki.IdKarty.ToString();
                numerArkuszaText.Text = _WzorcowanieSygDawki.IdArkusza.ToString();
                UstawDzisiejszaDate();
                WyswietlDane();
                return true;
            }
            else
            {
                numerKartyText.Text = _WzorcowanieSygDawki.IdKarty.ToString();
                numerArkuszaText.Text = _WzorcowanieSygDawki.IdArkusza.ToString();
                UstawDzisiejszaDate();
                WyswietlDanePodstawowe();
                protokolCombo.SelectedItem = protokolCombo.Items[protokolCombo.Items.Count - 1];
                return true;
            }
        }

        //---------------------------------------------------------------
        private void LiczCzasWzorcowy()
        //---------------------------------------------------------------
        {
            List<double> progi = TestujMozliwoscObliczeniaCzasu();

            if (progi != null)
            {
                List<double> wyniki = _WzorcowanieSygDawki.LiczCzasWzorcowy(N.doubleParse(odlegloscText.Text), Int32.Parse(zrodloText.Text), protokolCombo.Text, jednostkaCombo.Text, progi, dataWzorcowaniaDateTime.Value);

                for (UInt16 i = 0; i < wyniki.Count; ++i)
                    wynikiWzorcowaniaDataGrid.Rows[i].Cells["czasWzorcowyCol"].Value = wyniki[i].ToString("0.0");      
                
            }

            List<double> czas = TestujMozliwoscObliczeniaWartosciRzeczywistej();

            if (progi != null && czas != null)
            {
                List<double>[] wyniki;
                if (N.proceduraOd20230915(dataWzorcowaniaDateTime.Value))
                {
                    wyniki = _WzorcowanieSygDawki.LiczWartoscRzecyzwistaOd20230915(N.doubleParse(odlegloscText.Text), Int32.Parse(zrodloText.Text), protokolCombo.Text, jednostkaCombo.Text, czas, progi, dataWzorcowaniaDateTime.Value);
                }
                else
                {
                    wyniki = _WzorcowanieSygDawki.LiczWartoscRzecyzwistaOld(N.doubleParse(odlegloscText.Text), Int32.Parse(zrodloText.Text), protokolCombo.Text, jednostkaCombo.Text, czas, dataWzorcowaniaDateTime.Value);
                }

                for (UInt16 i = 0; i < wyniki[0].Count; ++i)
                {
                    wynikiWzorcowaniaDataGrid.Rows[i].Cells["wartoscRzeczywistaCol"].Value = wyniki[0][i].ToString("0.00");
                    wynikiWzorcowaniaDataGrid.Rows[i].Cells["niepewnoscCol"].Value = wyniki[1][i].ToString("0.00");
                    wynikiWzorcowaniaDataGrid.Rows[i].Cells["wspolczynnikCol"].Value = wyniki[2][i].ToString("0.00");
                    wynikiWzorcowaniaDataGrid.Rows[i].Cells["niepewnoscWspolczynnikaCol"].Value = wyniki[3][i].ToString("0.00");
                    podswietlNaCzerwono(wynikiWzorcowaniaDataGrid.Rows[i].Cells, wyniki[2][i], wyniki[3][i]);
                }
                
            }
        }

        //---------------------------------------------------------------
        private bool SprawdzPoprawnoscDanych()
        //---------------------------------------------------------------
        {
            if (numerKartyText.Text == "" || numerArkuszaText.Text == "" || typDozymetruText.Text == "" || numerFabrycznyDozymetruText.Text == "" ||
                typSondyCombo.SelectedIndex < 0 || numerFabrycznySondyCombo.SelectedIndex < 0)
            {
                MyMessageBox.Show("Błędne dane przyrządu.", "Uwaga");
                return false;
            }

            // inne nastawy
            if (inneNastawyText.Text == "")
                inneNastawyText.Text = "Brak";

            // napięcie zasilania
            if (napiecieZasilaniaSondyText.Text == "")
                napiecieZasilaniaSondyText.Text = "Nie dotyczy";

            // ciśnienie
            if (cisnienieText.Text == "")
                cisnienieText.Text = "0";

            // temperatura
            if (temperaturaText.Text == "")
                temperaturaText.Text = "0";

            // wilgotność
            if (wilgotnoscText.Text == "")
                wilgotnoscText.Text = "0";

            // Uwagi
            if (uwagiText.Text == "")
                uwagiText.Text = "Brak";

            // jeśli nie podano wybierz ostatni protokół
            if (protokolCombo.Text == "")
                protokolCombo.SelectedItem = protokolCombo.Items[protokolCombo.Items.Count - 1];

            // jeśli nie podano wybierz ostatni protokół
            if (jednostkaCombo.Text == "")
                jednostkaCombo.SelectedItem = protokolCombo.FindString("mSv/h");

            // odległość
            if (odlegloscText.Text == "")
                odlegloscText.Text = "0";

            // źródło
            if (zrodloText.Text == "")
                zrodloText.Text = "0";

            // wykonał
            if (wykonalText.Text == "")
                wykonalText.Text = "nie podano";

            // sprawdził
            if (sprawdzilText.Text == "")
                sprawdzilText.Text = "nie podano";

            return true;
        }

        //---------------------------------------------------------------
        private void UstawDzisiejszaDate()
        //---------------------------------------------------------------
        {
            dataWzorcowaniaDateTime.Value = DateTime.Today;
        }

        #region Wyswietlanie

        //---------------------------------------------------------------
        private void WyswietlDane()
        //---------------------------------------------------------------
        {
            WyswietlDanePrzyrzadu();
            WyswietlDateWzorcowania();
            WyswietlDaneWarunkow();
            WyswietlWszystkieJednostki();
            WyswietlKonkretnaJednostke();
            WyswietlWszystkieProtokoly();
            WyswietlKonkretnyProtokol();
            WyswietlDaneWzorcoweIPomiarowe();
            WyswietlDaneProtokolow();
        }

        //---------------------------------------------------------------
        private void WyswietlDanePodstawowe()
        //---------------------------------------------------------------
        {
            CzyscOkno();

            numerArkuszaText.Text = _WzorcowanieSygDawki.IdArkusza.ToString();
            dataWzorcowaniaDateTime.Value = DateTime.Today;

            WyswietlPodstawoweDanePrzyrzadu();
            WyswietlWszystkieJednostki();
            WyswietlWszystkieProtokoly();
            WyswietlWszystkieSondy();

            int nrPoprzedniejKalibracji = _WzorcowanieSygDawki.ZnajdzNrPoprzedniejKalibracji(typDozymetruText.Text, numerFabrycznyDozymetruText.Text);

            if (0 < nrPoprzedniejKalibracji)
            {
                uwagiText.Text = "Numer poprzedniego świadectwa " + nrPoprzedniejKalibracji + "/" + _WzorcowanieSygDawki.PobierzRok(nrPoprzedniejKalibracji) + ".";
            }
        }

        //---------------------------------------------------------------
        private void WyswietlDanePrzyrzadu()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzDanePrzyrzadu())
            {
                KlasyPomocniczeCez.Przyrzad przyrzad = _WzorcowanieSygDawki.Przyrzad;

                typDozymetruText.Text = przyrzad.TypDozymetru;
                numerFabrycznyDozymetruText.Text = przyrzad.NrFabrycznyDozymetru;
                inneNastawyText.Text = przyrzad.InneNastawy;
                napiecieZasilaniaSondyText.Text = przyrzad.NapiecieZasilaniaSondy;

                typSondyCombo.Items.Clear();
                numerFabrycznySondyCombo.Items.Clear();

                for (int i = 0; i < _WzorcowanieSygDawki.Sondy.Lista.Count; ++i)
                {
                    typSondyCombo.Items.Add(_WzorcowanieSygDawki.Sondy.Lista[i].Typ);
                    numerFabrycznySondyCombo.Items.Add(_WzorcowanieSygDawki.Sondy.Lista[i].NrFabryczny);
                }

                Sonda s = _WzorcowanieSygDawki.ZnajdzSondeWybranaPrzezUzytkwonika();

                numerFabrycznySondyCombo.SelectedIndex = numerFabrycznySondyCombo.Items.IndexOf(s.NrFabryczny);
            }
        }

        //---------------------------------------------------------------
        private void WyswietlDateWzorcowania()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzDateWzorcowania())
            {
                dataWzorcowaniaDateTime.Value = _WzorcowanieSygDawki.OdpowiedzBazy.Rows[0].Field<DateTime>(0);
            }
        }

        //---------------------------------------------------------------
        private void WyswietlDaneWarunkow()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzDaneWarunkow())
            {
                KlasyPomocniczeCez.Warunki warunki = _WzorcowanieSygDawki.Warunki;

                cisnienieText.Text = warunki.Cisnienie.ToString("0.0");
                temperaturaText.Text = warunki.Temperatura.ToString("0.0");
                wilgotnoscText.Text = warunki.Wilgotnosc.ToString("0.0");
                uwagiText.Text = warunki.Uwagi;
            }
        }

        //---------------------------------------------------------------
        private void WyswietlKonkretnyProtokol()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzKonkretnyProtokol())
            {
                int index = protokolCombo.Items.IndexOf(_WzorcowanieSygDawki.WybranyProtokol);

                if (index >= 0)
                    protokolCombo.SelectedIndex = index;
            }
        }

        //---------------------------------------------------------------
        private void WyswietlPodstawoweDanePrzyrzadu()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzPodstawoweDanePrzyrzadu())
            {
                typDozymetruText.Text = _WzorcowanieSygDawki.Przyrzad.TypDozymetru;
                numerFabrycznyDozymetruText.Text = _WzorcowanieSygDawki.Przyrzad.NrFabrycznyDozymetru;
            }
        }

        //---------------------------------------------------------------
        private void WyswietlWszystkieJednostki()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzWszystkieJednostki())
            {
                foreach (string nazwa in _WzorcowanieSygDawki.Jednostki.Nazwy)
                {
                    jednostkaCombo.Items.Add(nazwa);
                }
            }
        }

        //---------------------------------------------------------------
        private void WyswietlWszystkieProtokoly()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzWszystkieProtokoly())
            {
                foreach (DateTime data in _WzorcowanieSygDawki.Protokoly.Daty)
                {
                    protokolCombo.Items.Add(data.ToShortDateString());
                }
            }
        }

        //---------------------------------------------------------------
        private void WyswietlWszystkieSondy()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzWszystkieMozliweSondy())
            {
                foreach (Sonda sonda in _WzorcowanieSygDawki.Sondy.Lista)
                {
                    typSondyCombo.Items.Add(sonda.Typ);
                    numerFabrycznySondyCombo.Items.Add(sonda.NrFabryczny);
                }
            }
        }

        //---------------------------------------------------------------
        private void WyswietlDaneWzorcoweIPomiarowe()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzDaneWzorcoweIPomiarowe())
            {
                foreach (KlasyPomocniczeSygDawki.DawkaWartosciWzorcowoPomiarowe.DawkaWartoscWzorcowoPomiarowa dane in _WzorcowanieSygDawki.Pomiary.Dane)
                {
                    var index = wynikiWzorcowaniaDataGrid.Rows.Add(dane.Prog, "", dane.Tzmierzony, dane.WartRzeczywista, dane.Niepewnosc, dane.WartZmierzona, dane.Wspolczynnik, dane.Niepewnosc_wsp);
                    podswietlNaCzerwono(wynikiWzorcowaniaDataGrid.Rows[index].Cells, dane.Wspolczynnik, dane.Niepewnosc_wsp);
                }
            }

            WyswietlKonkretnaJednostke();
            WyswietlKonkretnyProtokol();

            odlegloscText.Text = _WzorcowanieSygDawki.Pomiary.odleglosc.ToString();
            zrodloText.Text = _WzorcowanieSygDawki.Pomiary.zrodlo.ToString();
        }

        private void podswietlNaCzerwono(DataGridViewCellCollection row, double wspolczynnik, double niepewnosc)
        {
            WzorcowanieMocDawkiForm.podswietlKomorke(wspolczynnik < 0.1 || wspolczynnik > 2.0, row["wspolczynnikCol"]);
            WzorcowanieMocDawkiForm.podswietlKomorke(wspolczynnik < 0.0000001 || niepewnosc / wspolczynnik > 0.4, row["niepewnoscWspolczynnikaCol"]);
        }

        //---------------------------------------------------------------
        private void WyswietlDaneProtokolow()
        //---------------------------------------------------------------
        {
            if (_WzorcowanieSygDawki.PobierzDaneProtokolow())
            {
                wykonalText.Text = _WzorcowanieSygDawki.Protokol.Wzorcujacy;
                sprawdzilText.Text = _WzorcowanieSygDawki.Protokol.Sprawdzajacy;
                dolaczDoSwiadectwaCheck.Checked = _WzorcowanieSygDawki.Protokol.Dolacz;
            }
        }

        //---------------------------------------------------------------
        private void WyswietlKonkretnaJednostke()
        //---------------------------------------------------------------
        {
            if(_WzorcowanieSygDawki.PobierzKonkretnaJednostke())
            {
                int index = jednostkaCombo.Items.IndexOf(_WzorcowanieSygDawki.WybranaJednostka);

                if (index >= 0)
                    jednostkaCombo.SelectedIndex = index;
            }
        }

        #endregion

        //---------------------------------------------------------------
        // jeśli nie jest to możliwe zwróci null
        List<double> TestujMozliwoscObliczeniaWartosciRzeczywistej()
        //---------------------------------------------------------------
        {
            int zmiennaTestowaInt;
            double zmiennaTestowaDouble;

            if (!N.doubleTryParse(odlegloscText.Text, out zmiennaTestowaDouble) ||
                !Int32.TryParse(zrodloText.Text, out zmiennaTestowaInt) ||
                "" == protokolCombo.Text || "" == jednostkaCombo.Text)
                return null;

            List<double> czasZmierzony = new List<double>();

            for (UInt16 i = 0; wynikiWzorcowaniaDataGrid.Rows[i].Cells[0].Value != null &&
                               wynikiWzorcowaniaDataGrid.Rows[i].Cells[1].Value != null &&
                               wynikiWzorcowaniaDataGrid.Rows[i].Cells[2].Value != null && i < wynikiWzorcowaniaDataGrid.Rows.Count - 1; ++i)
            {
                if (wynikiWzorcowaniaDataGrid.Rows[i].Cells["czasZmierzonyCol"].Value != null &&
                    N.doubleTryParse(wynikiWzorcowaniaDataGrid.Rows[i].Cells["czasZmierzonyCol"].Value.ToString(), out zmiennaTestowaDouble))
                {
                    czasZmierzony.Add(zmiennaTestowaDouble);
                }
                else
                {
                    return null;
                }
            }

            return czasZmierzony;
        }

        //---------------------------------------------------------------
        // jeśli nie jest to możliwe zwróci null
        List<double> TestujMozliwoscObliczeniaCzasu()
        //---------------------------------------------------------------
        {
            int zmiennaTestowaInt;
            double zmiennaTestowaDouble;

            if (!N.doubleTryParse(odlegloscText.Text, out zmiennaTestowaDouble) || 
                !Int32.TryParse(zrodloText.Text, out zmiennaTestowaInt)     ||
                "" == protokolCombo.Text || "" == jednostkaCombo.Text)
                return null;


            List<double> progi = new List<double>();

            for (UInt16 i = 0; wynikiWzorcowaniaDataGrid.Rows[i].Cells[0].Value != null && i < wynikiWzorcowaniaDataGrid.Rows.Count - 1; ++i)
            {
                if (wynikiWzorcowaniaDataGrid.Rows[i].Cells["progCol"].Value != null && 
                    N.doubleTryParse(wynikiWzorcowaniaDataGrid.Rows[i].Cells["progCol"].Value.ToString(), out zmiennaTestowaDouble))
                {
                    progi.Add(zmiennaTestowaDouble);
                }
                else
                {
                    return null;
                }
            }

            return progi;
        }

        //---------------------------------------------------------------
        private void ZamykanieOkna(object sender, FormClosingEventArgs e)
        //---------------------------------------------------------------
        {
            e.Cancel = !N.PotwierdzenieZapisz(this, ZapiszDane, true, false);
        }

        //---------------------------------------------------------------
        private bool ZapiszDane()
        //---------------------------------------------------------------
        {
            if (true == _WzorcowanieSygDawki.SprawdzCzyArkuszJestJuzZapisany())
            {
                if (false == PrzygotujDaneDoZapisu(true))
                    return false;

                // Nadpisywanie danych
                _WzorcowanieSygDawki.NadpiszDane();
            }
            else
            {
                if (false == PrzygotujDaneDoZapisu(false))
                    return false;

                Properties.Settings.Default.Wykonal = wykonalText.Text;
                Properties.Settings.Default.Sprawdzil = sprawdzilText.Text;
                Properties.Settings.Default.Save();

                // Zapisywanie danych
                _WzorcowanieSygDawki.ZapiszDane();
            }

            return true;
        }

        // tworzenie protokołu
        private void protokolMenuItem_Click(object sender, EventArgs e)
        {
            string sciezka = _DocumentationPathsLoader.GetPath("ProtokolySygnalizacjaDawkiWynik", Jezyk.PL) + numerKartyText.Text + "SygnalizacjaDawki.html";

            Dokumenty.ProtokolSygnalizacjaDawkiModel model = new Dokumenty.ProtokolSygnalizacjaDawkiModel(
                new DanePodstawoweModel(numerKartyText.Text, numerArkuszaText.Text, dataWzorcowaniaDateTime.Value),
                new DanePrzyrzaduModel(typDozymetruText.Text, numerFabrycznyDozymetruText.Text, inneNastawyText.Text, typSondyCombo.Text, numerFabrycznySondyCombo.Text, napiecieZasilaniaSondyText.Text),
                new DaneWarunkowModel(cisnienieText.Text, temperaturaText.Text, wilgotnoscText.Text, uwagiText.Text),
                new DaneWspolczynnikowModel(wykonalText.Text, sprawdzilText.Text));
            
            model.odleglosc = odlegloscText.Text;
            model.zrodlo = zrodloText.Text;
            model.jednostka = jednostkaCombo.Text;
            model.tabela = wynikiWzorcowaniaDataGrid;
            

            Dokumenty.ProtokolSygnalizacjaDawki protokol = new Dokumenty.ProtokolSygnalizacjaDawki(model);
            if (!protokol.generateDocument(sciezka))
            {
                MyMessageBox.Show("Nie podano wszystkich potrzebnych danych!", "Uwaga");
            }

            var szablon = new Szablony.wzorcowanie_wzor();
            szablon.typ = Szablony.wzorcowanie_wzor.Typ.SYGNALIZACJA_DAWKI;
            szablon.jezyk = Jezyk.PL;
            szablon.nrKarty = model.modelDanePodstawowe.nrKarty;
            szablon.nrArkusza = model.modelDanePodstawowe.nrArkusza;
            szablon.data = model.modelDanePodstawowe.data;
            szablon.jednostka = model.jednostka;
            szablon.uwagi = uwagiText.Text;

            szablon.przyrzad.typ = model.modelDanePrzyrzadu.typ;
            szablon.przyrzad.nrFabryczny = model.modelDanePrzyrzadu.nrFabryczny;
            szablon.przyrzad.inneNastawy = model.modelDanePrzyrzadu.inneNastawy;
            szablon.przyrzad.sondaTyp = model.modelDanePrzyrzadu.sondaTyp;
            szablon.przyrzad.sondaNrFabryczny = model.modelDanePrzyrzadu.sondaNrFabryczny;
            szablon.przyrzad.napiecieZasilaniaSondy = model.modelDanePrzyrzadu.napiecieZasilaniaSondy;

            szablon.warunki.cisnienie = model.modelDaneWarunkow.cisnienie;
            szablon.warunki.temperatura = model.modelDaneWarunkow.temperatura;
            szablon.warunki.wilgotnosc = model.modelDaneWarunkow.wilgotnosc;
            szablon.wykonal = model.modelDaneWspolczynnikow.wykonal;
            szablon.sprawdzil = model.modelDaneWspolczynnikow.sprawdzil;

            szablon.sygnalizacjaDawki.data = model.modelDanePodstawowe.data.ToShortDateString();
            szablon.sygnalizacjaDawki.odleglosc = model.odleglosc;
            szablon.sygnalizacjaDawki.zrodlo = model.zrodlo;
            var wyniki = Dokumenty.ProtokolSygnalizacjaDawkiWyniki.Pobierz(
                model.modelDanePodstawowe.data,
                model.modelDanePodstawowe.nrKarty,
                model.tabela);
            foreach (var wynik in wyniki)
            {
                var wpis = new Szablony.wzorcowanie_wzor.SygnalizacjaDawkiWynik();
                wpis.wartoscWzorcowa = wynik.wartoscWzorcowa;
                wpis.wartosc = wynik.wartosc;
                wpis.niepewnosc = wynik.niepewnosc;
                wpis.wspolczynnik = wynik.wspolczynnik;
                wpis.niepewnoscWspolczynnika = wynik.niepewnoscWspolczynnika;
                szablon.sygnalizacjaDawki.wyniki.Add(wpis);
            }

            szablon.Generate(this);
        }

        //*******************************************************************************************************************
        private void DodajWiersz(object sender, DataGridViewRowsAddedEventArgs e)
        //*******************************************************************************************************************
        {
            wynikiWzorcowaniaDataGrid.Rows[wynikiWzorcowaniaDataGrid.Rows.Count - 1].Cells["czasZmierzonyCol"].Value = "0,0";
        }

        //*******************************************************************************************************************
        private void daneWzorcoweBtn_Click(object sender, EventArgs e)
        //*******************************************************************************************************************
        {
            DaneWzorcoweMocDawki okno = new DaneWzorcoweMocDawki();

            try
            {
                okno.WyswietlDane(dataWzorcowaniaDateTime.Value, new DateTime(int.Parse(protokolCombo.Text.Substring(0, 4)), int.Parse(protokolCombo.Text.Substring(5, 2)), int.Parse(protokolCombo.Text.Substring(8, 2))), jednostkaCombo.Text);
                okno.Show();
            }
            catch (Exception)
            {
                MyMessageBox.Show("Brak wszystkich danych potrzebnych do wyświetlenia danych wzorcowych.", "Uwaga");
            }
        }

        private void PrzejdzDoKolejnegoPola(object sender, KeyPressEventArgs e)
        {
            // if enter
            if (e.KeyChar == 13)
                SelectNextControl((Control)sender, true, false, true, true);
        }

        private void cisnienieText_Leave(object sender, EventArgs e)
        {
            cisnienieText.Text = Narzedzia.Format.PoprawFormat(cisnienieText.Text, 1);
        }

        private void temperaturaText_Leave(object sender, EventArgs e)
        {
            temperaturaText.Text = Narzedzia.Format.PoprawFormat(temperaturaText.Text, 1);
        }

        private void wilgotnoscText_Leave(object sender, EventArgs e)
        {
            wilgotnoscText.Text = Narzedzia.Format.PoprawFormat(wilgotnoscText.Text, 1);
        }

        private void zapiszMenuItem_Click(object sender, EventArgs e)
        {
            N.PotwierdzenieZapisz(this, ZapiszDane, false, true);
        }

        private void cisnienieJednostkaLbl_Click(object sender, EventArgs e)
        {

        }

        private void warunkiPomiaroweText_TextChanged(object sender, EventArgs e)
        {
            N.SprawdzZakres(sender as TextBox);
        }
    }
}
