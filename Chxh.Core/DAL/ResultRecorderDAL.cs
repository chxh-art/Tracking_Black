using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Chxh.Core
{
    public partial class Bussiness : AccessBussiness
    {
        public DataTable GetResultRecorder(int bootsNumber)
        {
            string strSql = "SELECT * FROM ResultRecorder ORDER BY InningsNumber";// WHERE BootsNumber = " + bootsNumber + " ORDER BY InningsNumber";

            return db.GetDataTableFromDB(strSql);
        }

        public int DeleteResult(int bootsNumber, int inningsNumber)
        {
            string strSql = "DELETE FROM ResultRecorder WHERE BootsNumber = " + bootsNumber + " AND InningsNumber = " + inningsNumber;

            return db.ExcuteSql(strSql);
        }

        public int DeleteResult(int bootsNumber)
        {
            string strSql = "DELETE FROM ResultRecorder WHERE BootsNumber >= " + bootsNumber;

            return db.ExcuteSql(strSql);
        }

        public int AddResult(string result, int bootsNumber, int inningsNumber, int dianShu, int jiYing)
        {
            string strSql = "INSERT INTO ResultRecorder(Result,BootsNumber,InningsNumber,DianShu,JiYing) VALUES('" + result + "'," + bootsNumber + "," + inningsNumber + "," + dianShu + "," + jiYing + ")";

            return db.ExcuteSql(strSql);
        }

        public int UpdateDianShu(int bootsNumber, int inningsNumber, int dianShu)
        {
            string strSql = "UPDATE ResultRecorder SET DianShu = " + dianShu + " WHERE BootsNumber = " + bootsNumber + " AND InningsNumber = " + inningsNumber;

            return db.ExcuteSql(strSql);
        }
    }
}
