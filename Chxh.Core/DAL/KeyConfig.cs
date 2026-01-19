using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Chxh.Core
{
    public partial class Bussiness : AccessBussiness
    {
        public DataTable GetKeyConfigInfo()
        {
            string strSql = "SELECT * FROM KeyConfig";

            return db.GetDataTableFromDB(strSql);
        }

        public int UpdateKeyConfig(string KeyEncryption)
        {
            string strSql = "UPDATE KeyConfig SET KeyEncryption='" + KeyEncryption + "'";

            return db.ExcuteSql(strSql);
        }

        public int UpdateKeyConfigTimes(int times)
        {
            string strSql = "UPDATE KeyConfig SET [Times] = " + times;

            return db.ExcuteSql(strSql);
        }
    }
}
