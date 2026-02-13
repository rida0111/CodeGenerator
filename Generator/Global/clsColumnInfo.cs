
using Microsoft.Data.SqlClient;

namespace Global
{

    public class clsColumnInfo
    {
        public string Name { get; set; }
        public string SqlType { get; set; }
        public bool IsPrimaryKey { get; set; }

       public bool IsIdentity { get; set; }


        public static List<clsColumnInfo> GetColumns(string cs, string table)
        {
            var list = new List<clsColumnInfo>();
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @$"SELECT 
                                c.COLUMN_NAME,
                                c.DATA_TYPE,
                                CASE 
                                    WHEN k.COLUMN_NAME IS NOT NULL THEN 1
                                    ELSE 0
                                END AS IsPrimaryKey,
                                COLUMNPROPERTY(
                                    OBJECT_ID(c.TABLE_SCHEMA + '.' + c.TABLE_NAME),
                                    c.COLUMN_NAME,
                                    'IsIdentity'
                                ) AS IsIdentity
                            FROM INFORMATION_SCHEMA.COLUMNS c
                            LEFT JOIN (
                                SELECT ku.TABLE_NAME, ku.COLUMN_NAME
                                FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                                INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE ku
                                    ON tc.CONSTRAINT_NAME = ku.CONSTRAINT_NAME
                                WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
                            ) k
                                ON c.TABLE_NAME = k.TABLE_NAME 
                               AND c.COLUMN_NAME = k.COLUMN_NAME
                            WHERE c.TABLE_NAME = '{table}'
                            ORDER BY c.ORDINAL_POSITION";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Table", table);

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new clsColumnInfo
                {
                    Name = dr["COLUMN_NAME"].ToString(),
                    SqlType = dr["DATA_TYPE"].ToString(),
                    IsIdentity= Convert.ToBoolean(dr["IsPrimaryKey"]),
                    IsPrimaryKey = Convert.ToBoolean(dr["IsIdentity"])

                });
            }
            return list;

        }
    } 

}
