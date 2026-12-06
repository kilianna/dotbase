using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using Narzedzia;
using System.IO;

namespace DotBase
{
    namespace Dokumenty
    {
        class ProtokolSygnalizacjaDawkiModel
        {
            public DanePodstawoweModel modelDanePodstawowe;
            public DanePrzyrzaduModel modelDanePrzyrzadu;
            public DaneWarunkowModel modelDaneWarunkow;
            public DaneWspolczynnikowModel modelDaneWspolczynnikow;

            public string odleglosc;
            public string zrodlo;
            public string jednostka;
            public DataGridView tabela;

            public ProtokolSygnalizacjaDawkiModel(DanePodstawoweModel modelDanePodstawowe, DanePrzyrzaduModel modelDanePrzyrzadu, DaneWarunkowModel modelDaneWarunkow, DaneWspolczynnikowModel modelDaneWspolczynnikow)
            {
                this.modelDanePodstawowe = modelDanePodstawowe;
                this.modelDanePrzyrzadu = modelDanePrzyrzadu;
                this.modelDaneWarunkow = modelDaneWarunkow;
                this.modelDaneWspolczynnikow = modelDaneWspolczynnikow;
            }
        }

        class ProtokolSygnalizacjaDawkiWynik
        {
            public string wartoscWzorcowa;
            public string wartosc;
            public string niepewnosc;
            public string wspolczynnik;
            public string niepewnoscWspolczynnika;
        }

        class ProtokolSygnalizacjaDawkiWyniki
        {
            internal static IList<ProtokolSygnalizacjaDawkiWynik> Pobierz(DateTime data, string nrKarty, DataGridView tabela)
            {
                IList<double> computedFactors = null;
                IList<double> computedUncertainity = null;

                if (!N.proceduraOd20230915(data))
                {
                    computedFactors = SygnalizacjaDawkiUtils.computeFactors(nrKarty);
                    computedUncertainity = SygnalizacjaDawkiUtils.computeUncertainity(nrKarty);
                }

                var wyniki = new List<ProtokolSygnalizacjaDawkiWynik>();
                for (int i = 0; i < tabela.Rows.Count - 1; ++i)
                {
                    var wartosc = (tabela.Rows[i].Cells[3].Value is double) ? (double)tabela.Rows[i].Cells[3].Value :
                         (tabela.Rows[i].Cells[3].Value is Double) ? (Double)tabela.Rows[i].Cells[3].Value :
                         Double.Parse(tabela.Rows[i].Cells[3].Value.ToString());
                    var niep = (tabela.Rows[i].Cells[4].Value is double) ? (double)tabela.Rows[i].Cells[4].Value :
                         (tabela.Rows[i].Cells[4].Value is Double) ? (Double)tabela.Rows[i].Cells[4].Value :
                         Double.Parse(tabela.Rows[i].Cells[4].Value.ToString());

                    var wartoscStr = wartosc.ToString();
                    var niepStr = niep.ToString();

                    if (Math.Abs(niep) > 0.0000000001)
                    {
                        var digits = FormatowanieLiczb.CalcDigits(2, wartosc, 2, niep);
                        wartoscStr = FormatowanieLiczb.Fixed(wartosc, digits);
                        niepStr = FormatowanieLiczb.Fixed(niep, digits);
                    }

                    var wynik = new ProtokolSygnalizacjaDawkiWynik();
                    wynik.wartoscWzorcowa = tabela.Rows[i].Cells[0].Value.ToString();
                    wynik.wartosc = wartoscStr;
                    wynik.niepewnosc = niepStr;
                    wynik.wspolczynnik = computedFactors != null ? computedFactors[i].ToString("0.00") : tabela.Rows[i].Cells[6].Value.ToString();
                    wynik.niepewnoscWspolczynnika = computedFactors != null ? computedUncertainity[i].ToString("0.00") : tabela.Rows[i].Cells[7].Value.ToString();
                    wyniki.Add(wynik);
                }

                return wyniki;
            }
        }

        class ProtokolSygnalizacjaDawkiData
        {
            public enum DataType
            {
                ZRODLO, ODLEGLOSC, JEDNOSTKA, TABELA
            };

            private readonly IDictionary<DataType, String> m_documentData = new Dictionary<DataType, String>();

            public string getValue(DataType dataType)
            {
                return m_documentData[dataType];
            }

            public void setValue(DataType dataType, string value)
            {
                m_documentData.Add(dataType, value);
            }
        }

        class ProtokolSygnalizacjaDawki : WydrukiCez
        {
            ProtokolSygnalizacjaDawkiData m_data = new ProtokolSygnalizacjaDawkiData();
            ProtokolSygnalizacjaDawkiModel m_model;

            //***************************************************
            public ProtokolSygnalizacjaDawki(ProtokolSygnalizacjaDawkiModel model)
                : base(DocumentsTemplatesFactory.TemplateType.SCIEZKA_PROTOKOL_SYGNALIZACJA_DAWKI)
            //***************************************************
            {
                m_model = model;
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
                           WyplenijDaneWzorcoweIPomiarowe() &&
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
                    return PobierzDanePodstawowe(m_model.modelDanePodstawowe) &&
                           PobierzDanePrzyrzadu(m_model.modelDanePrzyrzadu) &&
                           PobierzDaneWarunkow(m_model.modelDaneWarunkow) &&
                           PobierzDaneWspolczynnikow(m_model.modelDaneWspolczynnikow) &&
                           PobierzDaneWzorcoweIPomiarowe(m_model.odleglosc, m_model.zrodlo, m_model.jednostka, ref m_model.tabela) &&
                           PobierzDaneZleceniodawcy(m_model.modelDanePodstawowe.nrKarty);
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

            //***************************************************
            public bool PobierzDaneWzorcoweIPomiarowe(string odleglosc, string zrodlo, string jednostka, ref DataGridView tabela)
            //***************************************************
            {
                m_data.setValue(ProtokolSygnalizacjaDawkiData.DataType.ODLEGLOSC, odleglosc);
                m_data.setValue(ProtokolSygnalizacjaDawkiData.DataType.ZRODLO, zrodlo);
                m_data.setValue(ProtokolSygnalizacjaDawkiData.DataType.JEDNOSTKA, jednostka.Replace("/h", "").Replace("/s", "").Replace("u", "&mu;"));

                StringBuilder tabelaDoWpisania = new StringBuilder();

                var wyniki = ProtokolSygnalizacjaDawkiWyniki.Pobierz(
                    m_model.modelDanePodstawowe.data,
                    m_model.modelDanePodstawowe.nrKarty,
                    tabela);

                for (int i = 0; i < wyniki.Count; ++i)
                {
                    var wynik = wyniki[i];

                    tabelaDoWpisania.Append(
                    String.Format("</tr><tr align=\"center\" valign=\"middle\"><td><span>{0}</span></td><td><span>{1} &plusmn; {2}</span></td><td><span>{3} &plusmn; {4} </span></td></tr>",
                                  wynik.wartoscWzorcowa,
                                  wynik.wartosc,
                                  wynik.niepewnosc,
                                  wynik.wspolczynnik,
                                  wynik.niepewnoscWspolczynnika));
                }

                m_data.setValue(ProtokolSygnalizacjaDawkiData.DataType.TABELA, tabelaDoWpisania.ToString());

                return true;
            }

            public bool WyplenijDaneWzorcoweIPomiarowe()
            {
                m_templateToFill.Replace("<!zrodlo>", m_data.getValue(ProtokolSygnalizacjaDawkiData.DataType.ZRODLO))
                                  .Replace("<!jednostka>", m_data.getValue(ProtokolSygnalizacjaDawkiData.DataType.JEDNOSTKA))
                                  .Replace("<!odleglosc>", m_data.getValue(ProtokolSygnalizacjaDawkiData.DataType.ODLEGLOSC))
                                  .Replace("<!tabela>", m_data.getValue(ProtokolSygnalizacjaDawkiData.DataType.TABELA));

                return true;
            }
        }
    }
}
