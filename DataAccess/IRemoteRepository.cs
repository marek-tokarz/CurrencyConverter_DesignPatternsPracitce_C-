using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.DataAccess
{
    public interface IRemoteRepository
    {
        public Task<string> GetData();
    }
}
