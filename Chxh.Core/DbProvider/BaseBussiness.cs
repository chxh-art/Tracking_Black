using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Reflection;

namespace Chxh.Core
{
    public delegate T DataConverter<T>(SqlDataReader reader);

    public class BaseBussiness : IDisposable
    {
        //protected static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        protected Sql_DbObject db;
        public BaseBussiness()
        {
            db = new Sql_DbObject("AppConfig", "TongPortalConStr");
        }


        public void Dispose()
        {
            db.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
