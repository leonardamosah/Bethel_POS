using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace Bethel_POS
{

    internal class DBCON
    {
        MySqlConnection con;

        public DBCON()
        {

            con = new MySqlConnection(@"Server =localhost; Database=bethel; Username= root; Pwd=");

        }

        //open connection
        public void opencon()
        {
            if (con.State != ConnectionState.Open)
            { con.Open(); }
        }

        //close connection
        public void closecon()
        {
            if(con.State != ConnectionState.Closed)
                { con.Close(); }
        }

        //getting data from the database
        public DataTable getdata(string procedureName, MySqlParameter[] procedureParams)
        {
            MySqlCommand command = new MySqlCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = procedureName;
            command.Connection = con;

            if (procedureParams != null)
            {
                for (int i = 0; i < procedureParams.Length; i++)
                {
                    command.Parameters.Add(procedureParams[i]);
                }
            }

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        //method to insert data

        public void setdata(string procedureName, MySqlParameter[] procedureParams)
        {
            MySqlCommand command = new MySqlCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = procedureName;
            command.Connection = con;

            if(procedureParams != null)
            {
                command.Parameters.AddRange(procedureParams);
            }

            command.ExecuteNonQuery();

        }

    }
}
