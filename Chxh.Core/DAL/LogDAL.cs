using System;
using System.Collections.Generic;
using System.Text;

namespace Chxh.Core
{
    public partial class Bussiness : AccessBussiness
    {
        public void AddLog(string remark)
        {
            string strSql = "INSERT INTO log(Remark) VALUES('" + remark + "')";

            db.ExcuteSql(strSql);
        }
    }
}
