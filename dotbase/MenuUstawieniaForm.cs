using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using DotBase.Baza;
using System.Data.OleDb;

namespace DotBase
{
    public partial class MenuUstawieniaForm : Form
    {
        public static bool _noScreeshot;

        //---------------------------------------------------------
        public MenuUstawieniaForm()
        //---------------------------------------------------------
        {
            InitializeComponent();
            
        }

        //---------------------------------------------------------
        // Budzet niepewnosc
        private void button1_Click(object sender, EventArgs e)
        //---------------------------------------------------------
        {
            BudzetNiepewnosciForm okno = new BudzetNiepewnosciForm();

            if (false == okno.Inicjalizuj())
            {
                MyMessageBox.Show("Brak odpowiednich danych w bazie do wyświetlenia.");
            }

            okno.ShowDialog();
        }

        //---------------------------------------------------------
        // protokoły kalibracyjne ławy
        private void button2_Click(object sender, EventArgs e)
        //---------------------------------------------------------
        {
            ProtokolyKalibracyjneForm okno = new ProtokolyKalibracyjneForm();
            
            if (false == okno.Inicjalizuj())
            {
                MyMessageBox.Show("Brak odpowiednich danych w bazie do wyświetlenia.");
            }

            okno.ShowDialog();
        }

        //---------------------------------------------------------
        // wzorcowanie źródeł
        private void button3_Click(object sender, EventArgs e)
        //---------------------------------------------------------
        {
            WzorcowanieZrodelForm okno = new WzorcowanieZrodelForm();
            
            if (false == okno.Inicjalizuj())
            {
                MyMessageBox.Show("Brak odpowiednich danych w bazie do wyświetlenia.");
            }

            okno.ShowDialog();
        }

        //---------------------------------------------------------
        // stałe
        private void button4_Click(object sender, EventArgs e)
        //---------------------------------------------------------
        {
            StaleForm okno = new StaleForm();

            if (false == okno.Inicjalizuj())
            {
                MyMessageBox.Show("Brak odpowiednich danych w bazie do wyświetlenia.");
            }

            okno.ShowDialog();
        }

        //---------------------------------------------------------
        private void button5_Click(object sender, EventArgs e)
        //---------------------------------------------------------
        {
            Close();
        }

        private void hasloBtn_Click(object sender, EventArgs e)
        {
            var form = new HasloForm();
            if (form.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
            {
                LogowanieForm.Instancja.Users.ChangeUserPassword(form.Nazwa, form.Haslo);
            }
        }

        private void eksportujBtn_Click(object sender, EventArgs e)
        {
            if (eksportujDlg.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
            {
                var form = new HasloForm();
                form.zmienInne("NOWA BAZA DANYCH");
                if (form.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
                {
                    var usunPersonalne = MessageBox.Show(this, "Czy usunąć dane personalne zleceniodawców?", "Pytanie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes;
                    if (!BazaDanychWrapper.Eksportuj(LogowanieForm.Instancja.PlikBazy, LogowanieForm.Instancja.Users.DatabasePassword, eksportujDlg.FileName, form.Haslo, usunPersonalne ? new BazaDanychWrapper.TransformujBazeDelegate(UsunDanePersonalne) : null))
                    {
                        MyMessageBox.Show(this, "Nie udało się wyeskportować bazy danych.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        #region Generator Lorem Ipsum do usuwania danych personalnych

        static string[] loremIpsumWords = @"Lorem Ipsum Id Scelerisque Ullamcorper Auctor Ex Cras Tempus Turpis Luctus Maecenas Quis Ornare Semper Lacus Libero Pulvinar Laoreet Et Ligula Hac Varius Non Sodales Sapien Quisque Dictumst Condimentum Dapibus Rhoncus Adipiscing Curabitur Leo Nullam Tincidunt Metus Imperdiet Nisi Eros Diam Lobortis Erat Pharetra Justo Bibendum Purus Nam Eu Feugiat Tristique Fusce Venenatis Ultricies Platea Arcu Vivamus Aliquet In Mattis Vulputate Lacinia Habitasse Porttitor Efficitur At Nibh Nulla Neque Odio Velit Magna Pellentesque Donec Commodo Malesuada Suspendisse Fermentum Eget Etiam Suscipit Amet Dui Interdum Rutrum Porta Volutpat Viverra Ac Vitae Tellus Vel Felis Congue Potenti Iaculis Gravida Massa Maximus Nec Euismod Ante Risus Est Convallis Elementum Orci Praesent Placerat Elit Duis Lectus Blandit Vestibulum Nisl Sed Facilisis Urna Cursus Hendrerit Sit Pretium Sollicitudin Enim Aenean Ut Facilisi Sem".Split(' ');

        private string loremIpsum(int minWords, int maxWords, int id, Random rnd)
        {
            int count = rnd.Next(minWords, maxWords + 1);
            var s = new StringBuilder();
            while (id > 0)
            {
                s.Append(loremIpsumWords[id % loremIpsumWords.Length]);
                s.Append(' ');
                id = id / loremIpsumWords.Length;
                count--;
            }
            if (count > 0 && s.Length > 0) {
                s.Append("Per ");
                count--;
            }
            for (int i = 0; i < count; i++)
            {
                s.Append(loremIpsumWords[rnd.Next(loremIpsumWords.Length)]);
                s.Append(' ');
            }
            return s.ToString().Substring(0, s.Length - 1);
        }

        private void UsunDanePersonalne(ConnectionManager manager)
        {
            var polecenie = manager.command(@"UPDATE Zleceniodawca SET
                Zleceniodawca = ID_zleceniodawcy,
                Adres = ID_zleceniodawcy,
                Osoba_kontaktowa = ID_zleceniodawcy,
                Telefon = ID_zleceniodawcy,
                Faks = ID_zleceniodawcy,
                email = ID_zleceniodawcy,
                Uwagi = ID_zleceniodawcy,
                NIP = ID_zleceniodawcy");
            polecenie.ExecuteNonQuery();
            polecenie.Dispose();
            polecenie = manager.command(@"SELECT ID_zleceniodawcy FROM Zleceniodawca");
            var adapter = new OleDbDataAdapter(polecenie);
            var dane = new DataTable();
            adapter.Fill(dane);
            for(int i = 0; i < dane.Rows.Count; i++)
            {
                int id = dane.Rows[i].Field<int>(0);
                var polecenie2 = manager.command(@"UPDATE Zleceniodawca SET 
                    Zleceniodawca = ?,
                    Adres = ?,
                    Osoba_kontaktowa = ?,
                    Telefon = ?,
                    Faks = ?,
                    email = ?,
                    Uwagi = ?,
                    NIP = ? WHERE ID_zleceniodawcy = ?");
                var rnd = new Random(id);
                addParameter(0, polecenie2, loremIpsum(3, 6, id, rnd));
                addParameter(1, polecenie2, loremIpsum(1, 2, 0, rnd) + " " + rnd.Next(10, 300) + "\r\n"
                    + rnd.Next(10, 99) + "-" + rnd.Next(100, 999) + " " + loremIpsum(1, 2, 0, rnd));
                addParameter(2, polecenie2, loremIpsum(2, 2, 0, rnd));
                addParameter(3, polecenie2, rnd.Next(100000000, 999999999).ToString());
                addParameter(4, polecenie2, rnd.Next(100000000, 999999999).ToString());
                addParameter(5, polecenie2, (loremIpsum(1, 2, 0, rnd) + "@" + loremIpsum(1, 1, 0, rnd) + ".pl").Replace(' ', '.').ToLower());
                addParameter(6, polecenie2, rnd.Next(10) == 0 ? loremIpsum(5, 20, 0, rnd) : "-");
                addParameter(7, polecenie2, rnd.Next(10000000, 99999999).ToString());
                addParameter(8, polecenie2, id);
                polecenie2.ExecuteNonQuery();
                polecenie2.Dispose();
            }
            dane.Dispose();
            adapter.Dispose();
            polecenie.Dispose();

            polecenie = manager.command(@"SELECT ID_zlecenia, Nazwa_platnika, Adres_platnika, NIP_platnika, Nr_zlecenia_klienta FROM Zlecenia");
            adapter = new OleDbDataAdapter(polecenie);
            dane = new DataTable();
            adapter.Fill(dane);
            var kolumnyZlecenia = new[] { "Nazwa_platnika", "Adres_platnika", "NIP_platnika", "Nr_zlecenia_klienta" };
            for (int i = 0; i < dane.Rows.Count; i++)
            {
                int? id = dane.Rows[i].Field<int?>(0);
                var rnd = new Random(id ?? i + 1);
                var zamienniki = new[]
                {
                    loremIpsum(3, 6, id ?? i + 1, rnd),
                    loremIpsum(1, 2, 0, rnd) + " " + rnd.Next(10, 300) + "\r\n"
                        + rnd.Next(10, 99) + "-" + rnd.Next(100, 999) + " " + loremIpsum(1, 2, 0, rnd),
                    rnd.Next(10000000, 99999999).ToString(),
                    loremIpsum(1, 2, 0, rnd) + "-" + rnd.Next(1000, 10000)
                };
                var set = new StringBuilder();
                var wartosci = new List<string>();
                for (int j = 0; j < kolumnyZlecenia.Length; j++)
                {
                    if (!string.IsNullOrWhiteSpace(Convert.ToString(dane.Rows[i][j + 1])))
                    {
                        if (set.Length > 0)
                            set.Append(", ");
                        set.Append(kolumnyZlecenia[j]).Append(" = ?");
                        wartosci.Add(zamienniki[j]);
                    }
                }
                if (set.Length > 0)
                {
                    var warunek = new StringBuilder();
                    var wartosciWarunku = new List<string>();
                    if (id.HasValue)
                    {
                        warunek.Append("ID_zlecenia = ?");
                        wartosciWarunku.Add(id.Value.ToString());
                    }
                    else
                    {
                        warunek.Append("ID_zlecenia IS NULL");
                        for (int j = 0; j < kolumnyZlecenia.Length; j++)
                        {
                            object wartosc = dane.Rows[i][j + 1];
                            warunek.Append(" AND ").Append(kolumnyZlecenia[j]);
                            if (wartosc == DBNull.Value)
                                warunek.Append(" IS NULL");
                            else
                            {
                                warunek.Append(" = ?");
                                wartosciWarunku.Add(Convert.ToString(wartosc));
                            }
                        }
                    }
                    using (var polecenie2 = manager.command("UPDATE Zlecenia SET " + set + " WHERE " + warunek))
                    {
                        for (int j = 0; j < wartosci.Count; j++)
                            addParameter(j, polecenie2, wartosci[j]);
                        if (id.HasValue)
                            addParameter(wartosci.Count, polecenie2, id.Value);
                        else
                        {
                            for (int j = 0; j < wartosciWarunku.Count; j++)
                                addParameter(wartosci.Count + j, polecenie2, wartosciWarunku[j]);
                        }
                        polecenie2.ExecuteNonQuery();
                    }
                }
            }
            dane.Dispose();
            adapter.Dispose();
            polecenie.Dispose();
        }

        private void addParameter(int id, OleDbCommand polecenie, string value)
        {
            var p = polecenie.Parameters.Add("a" + id, OleDbType.LongVarWChar, value.Length);
            p.Value = value;
            p.Direction = ParameterDirection.Input;
        }

        private void addParameter(int id, OleDbCommand polecenie, int value)
        {
            var p = polecenie.Parameters.Add("a" + id, OleDbType.Integer);
            p.Value = value;
            p.Direction = ParameterDirection.Input;
        }

        #endregion

    }
}
