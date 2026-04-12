using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace adtbessesbesseg
{
    class Adatbazis
    {
        string kapcsolat;

        public Adatbazis(string kapcsolat)
        {
            this.kapcsolat = kapcsolat;
        }

        public DataTable Lekerdez(string sql)
        {
            DataTable tabla = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(kapcsolat))
            {
                conn.Open();

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                adapter.Fill(tabla);
            }

            return tabla;
        }
    }
}
