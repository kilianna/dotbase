using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DotBase
{
    class DocumentData
    {
        public enum DataType
        {
            ADRES, EMAIL,
            FAKS,
            ID_KARTY, ID_ZLECENIA, ID_ZLECENIODAWCY,
            NR_REJESTRU,
            OSOBA_KONTAKTOWA,
            TELEFON,
            ZLECENIDOAWCA,
        };

        readonly private IDictionary<DataType, String> m_documentData = new Dictionary<DataType, String>();

        public string getValue(DataType dataType)
        {
            return m_documentData[dataType];
        }

        public void setValue(DataType dataType, string value)
        {
            m_documentData.Add(dataType, value);
        }
    }
}
