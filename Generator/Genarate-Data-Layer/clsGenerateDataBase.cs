using System.Text;
using System.Configuration;
using Global;

namespace Generate_Data_Access_Layer
{
    public class clsGenerateDataBase
    {
        static string Map(string sqlType)
        {
            return sqlType switch
            {
                "int" => "int",
                "bigint" => "long",
                "nvarchar" => "string",
                "varchar" => "string",
                "bit" => "bool",
                "datetime" => "DateTime",
                "decimal" => "decimal",
                "float" => "double",
                "money" => "decimal",
                _ => "string"
            };
        }

        static public void Generate(string tablename)
        {
            clsGenerateFolder.CreateFolder("MainFolder", "DataBaseCode");

            string className = tablename.EndsWith("s")
                ? tablename[..^1]
                : tablename;

            string cs = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            var columns = clsColumnInfo.GetColumns(cs, tablename);

            GenerateDtoWithDAL(className, columns);
        }

        static string GenerateDtoMapping(List<clsColumnInfo> cols, string objName)
        {
            var sb = new StringBuilder();
            foreach (var c in cols)
            {
                string type = Map(c.SqlType);
                sb.AppendLine($"                    {objName}.{c.Name} = ({type})dr[\"{c.Name}\"];");
            }
            return sb.ToString().TrimEnd();
        }

        static void GenerateDtoWithDAL(string className, List<clsColumnInfo> cols)
        {
            var props = new StringBuilder();
            var ctorParams = new StringBuilder();
            var ctorBody = new StringBuilder();
            var insertParams = new StringBuilder();
            var updateParams = new StringBuilder();
            var map = new StringBuilder();

            string PrimKeyName = cols.First(c => c.IsPrimaryKey).Name;

            int i = 0;
            int count = cols.Count;

            foreach (var c in cols)
            {

                string comma = (++i < count) ? "," : "";
                string type = Map(c.SqlType);
                props.AppendLine($"    public {type} {c.Name} {{ get; set; }}");

                string paramName = char.ToLower(c.Name[0]) + c.Name[1..];
                ctorParams.Append($"{type} {paramName}, ");
                ctorBody.AppendLine($"        {c.Name} = {paramName};");

                if (!c.IsPrimaryKey)
                    insertParams.AppendLine(
                        $"                cmd.Parameters.AddWithValue(\"@{c.Name}\", dto.{c.Name});");

                updateParams.AppendLine(
                    $"                cmd.Parameters.AddWithValue(\"@{c.Name}\", dto.{c.Name});");

                map.AppendLine(
                    $"                       ({type})dr[\"{c.Name}\"]{comma}");
            }


            string code = $@"
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;

public class {className}Dto
{{
{props}

    public {className}Dto({ctorParams.ToString().TrimEnd(',', ' ')})
    {{
{ctorBody}
    }}
}}

    public class cls{className}Data
    {{
                    
                   
        public static int AddNew({className}Dto dto)
        {{
            try
            {{
                string connectionString = ConfigurationManager.ConnectionStrings[""ConnectionString""].ConnectionString;

                using SqlConnection con = new SqlConnection(connectionString);
                using SqlCommand cmd = new SqlCommand(""sp_AddNew{className}"", con);
                cmd.CommandType = CommandType.StoredProcedure;

{insertParams}

                SqlParameter outId = new SqlParameter(""@NewId"", SqlDbType.Int)
                {{
                   Direction = ParameterDirection.Output
                }};

                cmd.Parameters.Add(outId);

                con.Open();
                cmd.ExecuteNonQuery();

                return (int)outId.Value;
            }}
            catch 
            {{ 
               return -1; 
            }}
        }}

                   
        public static bool GetById({className}Dto dto)
        {{
            try
            {{
                string connectionString = ConfigurationManager.ConnectionStrings[""ConnectionString""].ConnectionString;

                using SqlConnection con = new SqlConnection(connectionString);
                using SqlCommand cmd = new SqlCommand(""sp_Get{className}ById"", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(""@{PrimKeyName}"", dto.{PrimKeyName});

                con.Open();
                using SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {{
{GenerateDtoMapping(cols, "dto")}
                  return true;
                }}
                return false;
            }}
            catch 
            {{ 
                return false; 
            }}
        }}

            
        public static List<{className}Dto> GetAll()
        {{
            var list = new List<{className}Dto>();
            try
            {{
                string connectionString = ConfigurationManager.ConnectionStrings[""ConnectionString""].ConnectionString;

                using SqlConnection con = new SqlConnection(connectionString);
                using SqlCommand cmd = new SqlCommand(""sp_GetAll{className}"", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {{
                     list.Add(new {className}Dto(
{map}
                    ));
                }}
            }} 
            catch 
            {{ 
               return null; 
            }}

            return list;
        }}

                    
        public static bool Update({className}Dto dto)
        {{
            try
            {{
                string connectionString = ConfigurationManager.ConnectionStrings[""ConnectionString""].ConnectionString;

                using SqlConnection con = new SqlConnection(connectionString);
                using SqlCommand cmd = new SqlCommand(""sp_Update{className}"", con);
                cmd.CommandType = CommandType.StoredProcedure;

{updateParams}

                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }} 
            catch 
            {{
               return false;
            }}
        }}

                   
        public static bool Delete(int id)
        {{
            try
            {{
                string connectionString = ConfigurationManager.ConnectionStrings[""ConnectionString""].ConnectionString;

                using SqlConnection con = new SqlConnection(connectionString);
                using SqlCommand cmd = new SqlCommand(""sp_Delete{className}"", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(""@{PrimKeyName}"", id);

                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }} 
            catch 
            {{ 
               return false;
            }}
        }}

    }}";



            File.WriteAllText($@"C:\MainFolder\DataBaseCode\cls{className}Data.cs", code.Trim());
        }


    }
}
