using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace WinFormsApp1.DataAccess
{
    public class NBPRemoteRepository : IRemoteRepository
    {
        string URL = "https://static.nbp.pl/dane/kursy/xml/LastA.xml";

        public async Task <string> GetData()
        {
            using var httpClient = new HttpClient();

            try
            {
                byte[] bytes = await httpClient.GetByteArrayAsync(URL);

                // Usuń BOM UTF-8, jeśli plik go zawiera.
                int offset = bytes.Length >= 3 &&
                             bytes[0] == 0xEF &&
                             bytes[1] == 0xBB &&
                             bytes[2] == 0xBF
                    ? 3
                    : 0;

                // Kodowanie używane przez wiele plików XML NBP.
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                return Encoding.GetEncoding(1250).GetString(bytes, offset, bytes.Length - offset);
            }
            catch (HttpRequestException ex)
            {
                // Na czas testów nie ukrywaj błędu:
                throw new InvalidOperationException("Nie udało się pobrać danych NBP.", ex);
            }
        }
    }
}
