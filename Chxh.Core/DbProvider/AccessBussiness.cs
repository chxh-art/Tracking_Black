using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Configuration;
using System.Data.OleDb;

namespace Chxh.Core
{

    public class AccessBussiness : IDisposable
    {
        //protected static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        protected AccessHelper db;

        public AccessBussiness()
        {
            //db = new AccessHelper(ConfigurationManager.AppSettings["TongPortalConStr"]);
            db = new AccessHelper("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Tracking.dat");
        }

        public void Dispose()
        {
            db.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
