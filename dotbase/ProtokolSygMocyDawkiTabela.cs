using DotBase.Dokumenty;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DotBase
{
    namespace Dokumenty
    {
        class ProtokolSygMocyDawkiWynik
        {
            public string prog;
            public string wartosc;
            public string niepewnosc;
            public string wspolczynnik;
            public string niepewnoscWspolczynnika;
        }

        class ProtokolSygMocyDawkiWyniki
        {
            internal static IList<ProtokolSygMocyDawkiWynik> Pobierz(DateTime data, string nrKarty, DataGridView tabela)
            {
                IList<double> computedFactors;
                IList<double> computedUncertainity;

                if (N.proceduraOd20230915(data))
                {
                    var wspolczynnik = new List<double>();
                    var niepewnoscWspolczynnika = new List<double>();
                    for (int i = 0; i < tabela.Rows.Count - 1; ++i)
                    {
                        wspolczynnik.Add(N.doubleParse(tabela.Rows[i].Cells[7].Value.ToString()));
                        niepewnoscWspolczynnika.Add(N.doubleParse(tabela.Rows[i].Cells[8].Value.ToString()));
                    }
                    computedFactors = wspolczynnik;
                    computedUncertainity = niepewnoscWspolczynnika;
                }
                else
                {
                    computedFactors = SygnalizacjaMocyDawkiUtils.computeFactors(nrKarty);
                    computedUncertainity = SygnalizacjaMocyDawkiUtils.computeUncertainity(nrKarty);
                }

                var wyniki = new List<ProtokolSygMocyDawkiWynik>();
                for (int i = 0; i < tabela.Rows.Count - 1; ++i)
                {
                    var wartosc = (tabela.Rows[i].Cells[5].Value is double) ? (double)tabela.Rows[i].Cells[5].Value :
                         (tabela.Rows[i].Cells[5].Value is Double) ? (Double)tabela.Rows[i].Cells[5].Value :
                         Double.Parse(tabela.Rows[i].Cells[5].Value.ToString());
                    var niep = (tabela.Rows[i].Cells[6].Value is double) ? (double)tabela.Rows[i].Cells[6].Value :
                         (tabela.Rows[i].Cells[6].Value is Double) ? (Double)tabela.Rows[i].Cells[6].Value :
                         Double.Parse(tabela.Rows[i].Cells[6].Value.ToString());

                    var wartoscStr = wartosc.ToString();
                    var niepStr = niep.ToString();

                    if (Math.Abs(niep) > 0.0000000001)
                    {
                        var digits = FormatowanieLiczb.CalcDigits(2, wartosc, 2, niep);
                        wartoscStr = FormatowanieLiczb.Fixed(wartosc, digits);
                        niepStr = FormatowanieLiczb.Fixed(niep, digits);
                    }

                    var wynik = new ProtokolSygMocyDawkiWynik();
                    wynik.prog = tabela.Rows[i].Cells[0].Value.ToString();
                    wynik.wartosc = wartoscStr;
                    wynik.niepewnosc = niepStr;
                    wynik.wspolczynnik = computedFactors[i].ToString("0.00");
                    wynik.niepewnoscWspolczynnika = computedUncertainity[i].ToString("0.00");
                    wyniki.Add(wynik);
                }

                return wyniki;
            }
        }

        class ProtokolSygMocyDawkiTabela : WydrukiCez
        {
            WzorcowanieSygnalizacjaMocyDawkiDataModel m_dataModel;

            public ProtokolSygMocyDawkiTabela(WzorcowanieSygnalizacjaMocyDawkiDataModel dataModel)
                : base(DocumentsTemplatesFactory.TemplateType.SCIEZKA_PROTOKOL_SYGNALIZACJA_MOCY_DAWKI_TABELA)
            {
                m_dataModel = dataModel;
            }

            //***************************************************
            public bool PobierzDaneWzorcoweIPomiarowe(string jednostka, ref DataGridView tabela)
            //***************************************************
            {
                m_templateToFill.Replace("<!jednostka>", jednostka);

                String tabelaDoWpisania = "";
                var wyniki = ProtokolSygMocyDawkiWyniki.Pobierz(
                    m_dataModel.modelDanePodstawowe.data,
                    m_dataModel.modelDanePodstawowe.nrKarty,
                    tabela);

                for (int i = 0; i < wyniki.Count; ++i)
                {
                    var wynik = wyniki[i];
                    tabelaDoWpisania +=
                    String.Format("</tr><tr align=\"center\" valign=\"middle\"><td><span>{0}</span></td><td><span>{1} &plusmn; {2}</span></td><td><span>{3} &plusmn; {4}</span></td></tr>",
                                 wynik.prog,
                                 wynik.wartosc,
                                 wynik.niepewnosc,
                                 wynik.wspolczynnik,
                                 wynik.niepewnoscWspolczynnika);
                }

                m_templateToFill.Replace("<!tabela>", tabelaDoWpisania);

                return true;
            }

            #region Document generation
            override protected bool fillDocument()
            {
                try
                {
                    return WypelnijDanePodstawowe() &&
                           WypelnijDanePrzyrzadu() &&
                           WypelnijDaneWarunkow() &&
                           WypelnijDaneWspolczynnikow() &&
                           WypelnijDaneZleceniodawcy(m_templateToFill);
                }
                catch (Exception)
                {
                    return false;
                }
            }

            override protected bool retrieveAllData()
            {
                try
                {
                    return PobierzDanePodstawowe(m_dataModel.modelDanePodstawowe) &&
                           PobierzDanePrzyrzadu(m_dataModel.modelDanePrzyrzadu) &&
                           PobierzDaneWarunkow(m_dataModel.modelDaneWarunkow) &&
                           PobierzDaneWspolczynnikow(m_dataModel.modelDaneWspolczynnikow) &&
                           PobierzDaneWzorcoweIPomiarowe(m_dataModel.jednostka, ref m_dataModel.dataGridView) &&
                           PobierzDaneZleceniodawcy(m_dataModel.modelDanePodstawowe.nrKarty);
                }
                catch (Exception)
                {
                    return false;
                }
            }

            override protected bool saveDocument(string path)
            {
                try
                {
                    using (StreamWriter streamWriter = new StreamWriter(path, false, Encoding.UTF8))
                    {
                        streamWriter.Write(m_templateToFill.ToString());
                    }
                }
                catch (Exception)
                {
                    return false;
                }

                return true;
            }
            #endregion
        }
    }
}
