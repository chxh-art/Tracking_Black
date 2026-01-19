using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Chxh.Core
{
    public partial class Bussiness : AccessBussiness
    {
        public DataTable GetConfigInfo()
        {
            string strSql = "SELECT * FROM Config";

            return db.GetDataTableFromDB(strSql);
        }

        public int NewGames(int InningsNumber)
        {
            string strSql = "UPDATE Config SET InningsNumber=" + InningsNumber + ",CanNew = 0";

            return db.ExcuteSql(strSql);
        }

        public int SetCanNew()
        {
            string strSql = "UPDATE Config SET CanNew = 1";

            return db.ExcuteSql(strSql);
        }

        public int NewBoots(int bootsNumber)
        {
            string strSql = "UPDATE Config SET BootsNumber=" + bootsNumber + ",InningsNumber=0,CanNew = 0";

            return db.ExcuteSql(strSql);
        }

        public int UpdateConfig(int bootsNumber, int InningsNumber = 0)
        {
            string strSql = "UPDATE Config SET BootsNumber=" + bootsNumber + ",InningsNumber=" + InningsNumber;

            return db.ExcuteSql(strSql);
        }

        public int UpdateConfig(int language, string min, string max, string min_t, string max_t, string min_d, string max_d, string min_l, string max_l, string min_p, string max_p, string min_x, string max_x, string tablet, string gongGao, string com, string rate, string tanChu, int isShowTime, int timeType, string background, int isShowDaLuLX, int isShowResultLX, int isDaLuShowLucky, int isResultShowLucky, int SXLOnOff)
        {
            string strSql = "UPDATE Config SET [Language] = " + language + ",MinBet='" + min + "',MaxBet='" + max + "',MinBet_T='" + min_t + "',MaxBet_T='" + max_t + "',MinBet_D='" + min_d + "',MaxBet_D='" + max_d + "',MinBet_L='" + min_l + "',MaxBet_L='" + max_l + "',MinBet_P='" + min_p + "',MaxBet_P='" + max_p + "',MinBet_X='" + min_x + "',MaxBet_X='" + max_x + "',GongGao='" + gongGao + "',TabletNumber='" + tablet + "',Com='" + com + "',Rate=" + rate + ",tanChu=" + tanChu + ",IsShowTime = " + isShowTime + ", TimeType = " + timeType + ", BackgroundColor = '" + background + "', IsDaLuShowLX = " + isShowDaLuLX + ", IsResultShowLX = " + isShowResultLX + ", IsDaLuShowLucky = " + isDaLuShowLucky + ", IsResultShowLucky = " + isResultShowLucky + ", SXLOnOff = " + SXLOnOff;

            return db.ExcuteSql(strSql);
        }

        public int UpdateConfig(string min, string max, string min_t, string max_t, string min_d, string max_d, string tablet, string gongGao, string com, string rate, string tanChu, int isShowTime, int timeType, string background, int isShowDaLuPair, int isShowResultPair)
        {
            string strSql = "UPDATE Config SET MinBet='" + min + "',MaxBet='" + max + "',MinBet_T='" + min_t + "',MaxBet_T='" + max_t + "',MinBet_D='" + min_d + "',MaxBet_D='" + max_d + "',GongGao='" + gongGao + "',TabletNumber='" + tablet + "',Com='" + com + "',Rate=" + rate + ",tanChu=" + tanChu + ",IsShowTime = " + isShowTime + ", TimeType = " + timeType + ", BackgroundColor = '" + background + "', IsDaLuShowPair = " + isShowDaLuPair + ", IsResultShowPair = " + isShowResultPair;

            return db.ExcuteSql(strSql);
        }

        public int UpdateConfig(string com, string rate)
        {
            string strSql = "UPDATE Config SET Com='" + com + "',Rate=" + rate;

            return db.ExcuteSql(strSql);
        }

        public int UpdateLogo(string logo)
        {
            string strSql = "UPDATE Config SET LogoUrl='" + logo + "'";

            return db.ExcuteSql(strSql);
        }
    }
}
