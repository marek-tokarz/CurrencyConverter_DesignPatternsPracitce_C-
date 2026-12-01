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
            HttpClient httpClient = new HttpClient();
            try
            {
                string responseBody = await httpClient.GetStringAsync(URL);
                return responseBody;
            }
            catch (HttpRequestException ex)
            {
                // Exception handling
            }
            return string.Empty;
        }
    }
}
