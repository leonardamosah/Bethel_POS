using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace Bethel_POS
{
    internal class CategoryClass
    {
        //insert category
        public void insertcategory(string catname)
        {
            DBCON db = new DBCON();
            db.opencon();
            MySqlParameter[] parameters = new MySqlParameter[1];

            parameters[0] = new MySqlParameter("@catname", MySqlDbType.VarChar);
            parameters[0].Value = catname; 

            db.setdata("insertcategory", parameters);
            db.closecon();
        }

        //delete category
        public void deletecategory(int catid)
        {
            DBCON db = new DBCON();
            DataTable table = new DataTable();

            MySqlParameter[] parameters = new MySqlParameter[1];

            parameters[0] = new MySqlParameter("@catid", MySqlDbType.Int32);
            parameters[0].Value = catid;

            db.opencon();
            db.setdata("deletecategory", parameters);
            db.closecon();
        }

        //update category
        public void updatecategory(int catid, string name)
        {
            DBCON db = new DBCON();
            db.opencon();
            DataTable table = new DataTable();
            MySqlParameter[] parameters = new MySqlParameter[2];

            parameters[0] = new MySqlParameter("@catid", MySqlDbType.Int32);
            parameters[0].Value = catid;

            parameters[1] = new MySqlParameter("@name", MySqlDbType.VarChar);
            parameters[1].Value = name;

            db.setdata("updatecategory", parameters );
            db.closecon();

        }

        //method for search category
        public DataTable searchcategory(string valuetosearch)
        {
            DBCON db = new DBCON();
            db.opencon();

            DataTable table = new DataTable();
            MySqlParameter[] parameters = new MySqlParameter[1];

            parameters[0] = new MySqlParameter("@value", MySqlDbType.VarChar);
            parameters[0].Value = valuetosearch;

            table = db.getdata("searchcategory", parameters);
            db.closecon();
            return table;   
        }

    }
}
