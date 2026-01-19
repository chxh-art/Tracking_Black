using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace Chxh.Core
{
    public sealed class AccessHelper
    {
        private string conn_str = null;

        private OleDbConnection ole_connection = null;
        private OleDbCommand ole_command = null;
        private OleDbDataReader ole_reader = null;
        private OleDbDataAdapter ole_adapter = null;

        private DataTable dt = null;


        private void InitDB()
        {

            ole_connection = new OleDbConnection(conn_str); //创建实例

            ole_command = new OleDbCommand();

        }



        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="db_path">数据库路径</param>
        public AccessHelper(string db_path)
        {
            conn_str = db_path;

            InitDB();
        }


        private static bool OpenConnection(OleDbConnection _oledbConnection)
        {
            bool result = false;
            try
            {
                if (_oledbConnection.State != ConnectionState.Open)
                {
                    _oledbConnection.Open();
                    if (_oledbConnection.State != ConnectionState.Open)
                    {
                        result = false;
                    }
                    else
                    {
                        result = true;
                    }
                }
                else
                {
                    result = true;
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                //ApplicationLog.WriteError("打开数据库连接错误:" + ex.Message.Trim());
                result = false;
            }

            return result;
        }



        /// <summary>
        /// 转换数据格式
        /// </summary>
        /// <param name="reader">数据源</param>
        /// <returns>数据列表</returns>
        private DataTable ConvertOleDbReaderToDataTable(ref OleDbDataReader reader)
        {
            DataTable dt_tmp = null;
            DataRow dr = null;

            int data_column_count = 0;
            int i = 0;



            data_column_count = reader.FieldCount;
            dt_tmp = BuildAndInitDataTable(data_column_count);



            if (dt_tmp == null)
            {
                return null;
            }



            while (reader.Read())
            {

                dr = dt_tmp.NewRow();

                for (i = 0; i < data_column_count; ++i)
                {
                    dr[i] = reader[i];
                }

                dt_tmp.Rows.Add(dr);
            }

            return dt_tmp;
        }



        /// <summary>
        /// 创建并初始化数据列表
        /// </summary>
        /// <param name="Field_Count">列的个数</param>
        /// <returns>数据列表</returns>
        private DataTable BuildAndInitDataTable(int Field_Count)
        {
            DataTable dt_tmp = null;
            DataColumn dc = null;

            int i = 0;



            if (Field_Count <= 0)
            {
                return null;
            }


            dt_tmp = new DataTable();


            for (i = 0; i < Field_Count; ++i)
            {
                dc = new DataColumn(i.ToString());
                dt_tmp.Columns.Add(dc);
            }

            return dt_tmp;
        }



        /// <summary>
        /// 从数据库里面获取数据
        /// </summary>
        /// <param name="strSql">查询语句</param>
        /// <returns>数据列表</returns>
        public bool GetReader(ref OleDbDataReader ResultDataReader, string strSql, OleDbParameter[] OleDbParameters)
        {
            if (conn_str == null)
            {
                return false;
            }

            if (!OpenConnection(this.ole_connection)) return false;

            try
            {
                this.ole_command = new OleDbCommand();
                ole_command.CommandText = strSql;
                ole_command.Connection = ole_connection;

                foreach (OleDbParameter parameter in OleDbParameters)
                {
                    this.ole_command.Parameters.Add(parameter);
                }

                ResultDataReader = ole_command.ExecuteReader(CommandBehavior.CloseConnection);

                return true;
            }
            catch (System.Exception ex)
            {
                //ApplicationLog.WriteError("执行: " + strSql + "错误信息为: " + ex.Message.Trim());
                return false;
            }
            finally
            {
                //if (ole_connection.State != ConnectionState.Closed)
                //{
                //    ole_connection.Close();
                //}
            }
        }

        public bool GetReader(ref OleDbDataReader ResultDataReader, string strSql, string strCountSql, OleDbParameter[] OleDbParameters, ref int recordCount)
        {
            if (conn_str == null)
            {
                return false;
            }

            if (!OpenConnection(this.ole_connection)) return false;

            try
            {
                this.ole_command = new OleDbCommand();
                ole_command.CommandText = strSql;
                ole_command.Connection = ole_connection;

                foreach (OleDbParameter parameter in OleDbParameters)
                {
                    this.ole_command.Parameters.Add(parameter);
                }

                ResultDataReader = ole_command.ExecuteReader(CommandBehavior.CloseConnection);

                ole_command.CommandText = strSql;

                recordCount = (int)ole_command.ExecuteScalar();

                return true;
            }
            catch (System.Exception ex)
            {
                //ApplicationLog.WriteError("执行: " + strSql + "错误信息为: " + ex.Message.Trim());
                return false;
            }
            finally
            {
                //if (ole_connection.State != ConnectionState.Closed)
                //{
                //    ole_connection.Close();
                //}
            }
        }



        /// <summary>
        /// 从数据库里面获取数据
        /// </summary>
        /// <param name="strSql">查询语句</param>
        /// <returns>数据列表</returns>
        public DataTable GetDataTableFromDB(string strSql)
        {
            if (conn_str == null)
            {
                return null;
            }

            if (!OpenConnection(this.ole_connection)) return null;
            DataTable newDT = new DataTable();
            try
            {
                ole_command.CommandText = strSql;
                ole_command.Connection = ole_connection;


                ole_adapter = new OleDbDataAdapter();
                ole_adapter.SelectCommand = ole_command;
                DataSet ds = new DataSet();
                ole_adapter.Fill(ds);

                if (ds != null && ds.Tables.Count > 0)
                {
                    newDT = ds.Tables[0];
                }

            }
            catch (OleDbException ex)
            {
                //ApplicationLog.WriteError("执行: " + strSql + "错误信息为: " + ex.Message.Trim());
            }
            finally
            {
                if (ole_connection.State != ConnectionState.Closed)
                {
                    ole_connection.Close();
                }
            }

            return newDT;
        }


        /// <summary>
        /// 执行sql语句
        /// </summary>
        /// <param name="strSql">sql语句</param>
        /// <returns>返回结果</returns>
        public object ExecuteScalar(string strSql)
        {
            object nResult = null;


            if (!OpenConnection(this.ole_connection)) return 0;

            try
            {
                ole_command.Connection = ole_connection;
                ole_command.CommandText = strSql;

                nResult = ole_command.ExecuteScalar();
            }
            catch (OleDbException ex)
            {
                //ApplicationLog.WriteError("执行: " + strSql + "错误信息为: " + ex.Message.Trim());
                return nResult;
            }
            finally
            {
                if (ole_connection.State != ConnectionState.Closed)
                {
                    ole_connection.Close();
                }
            }

            return nResult;
        }



        /// <summary>
        /// 执行sql语句
        /// </summary>
        /// <param name="strSql">sql语句</param>
        /// <returns>返回结果</returns>
        public int ExcuteSql(string strSql)
        {
            int nResult = 0;


            if (!OpenConnection(this.ole_connection)) return 0;

            try
            {
                ole_command.Connection = ole_connection;
                ole_command.CommandText = strSql;

                nResult = ole_command.ExecuteNonQuery();
            }
            catch (OleDbException ex)
            {
                //ApplicationLog.WriteError("执行: " + strSql + "错误信息为: " + ex.Message.Trim());
                return nResult;
            }
            finally
            {
                if (ole_connection.State != ConnectionState.Closed)
                {
                    ole_connection.Close();
                }
            }

            return nResult;
        }

        public bool RunProcedure(string ProcedureName, OleDbParameter[] OleDbParameters)
        {
            if (!OpenConnection(this.ole_connection)) return false;

            try
            {
                this.ole_command = new OleDbCommand();
                this.ole_command.Connection = this.ole_connection;
                this.ole_command.CommandType = CommandType.Text;
                this.ole_command.CommandText = ProcedureName;

                foreach (OleDbParameter parameter in OleDbParameters)
                {
                    this.ole_command.Parameters.Add(parameter);
                }

                int rows = this.ole_command.ExecuteNonQuery();
                //this._SqlCommand.BeginExecuteNonQuery(RunProcedureCallback, null);
            }
            catch (OleDbException ex)
            {
                //ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
                return false;
            }
            finally
            {
                this.ole_connection.Close();
                this.Dispose(true);
            }

            return true;
        }

        public int RunProcedureAsInt(string ProcedureName, OleDbParameter[] OleDbParameters)
        {
            if (!OpenConnection(this.ole_connection)) return 0;

            try
            {
                this.ole_command = new OleDbCommand();
                this.ole_command.Connection = this.ole_connection;
                this.ole_command.CommandType = CommandType.Text;
                this.ole_command.CommandText = ProcedureName;

                foreach (OleDbParameter parameter in OleDbParameters)
                {
                    this.ole_command.Parameters.Add(parameter);
                }

                this.ole_command.ExecuteNonQuery();


                this.ole_command.CommandText = "SELECT @@IDENTITY";
                return (int)this.ole_command.ExecuteScalar();
                //this._SqlCommand.BeginExecuteNonQuery(RunProcedureCallback, null);
            }
            catch (OleDbException ex)
            {
                //ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
                return 0;
            }
            finally
            {
                this.ole_connection.Close();
                this.Dispose(true);
            }
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(true);
        }

        private void Dispose(bool disposing)
        {
            if (!disposing)
                return;

            if (this.ole_adapter != null)
            {
                if (this.ole_adapter.SelectCommand != null)
                {
                    if (this.ole_command.Connection != null)
                        this.ole_adapter.SelectCommand.Connection.Dispose();
                    this.ole_adapter.SelectCommand.Dispose();
                }
                this.ole_adapter.Dispose();
                this.ole_adapter = null;
            }
        }
    }
}

