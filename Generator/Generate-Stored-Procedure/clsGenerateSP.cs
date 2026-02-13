
using System.Configuration;
using System.Text;
using Global;


namespace Generate_Stored_Procedure
{
    public class clsGenerateSP
    {

        private static string SqlType(string sql)
        {
            return sql switch
            {
                "int" => "INT",
                "bigint" => "BIGINT",
                "smallint"=>"SMALLINT",
                "nvarchar" => "NVARCHAR(255)",
                "varchar" => "VARCHAR(255)",
                "bit" => "BIT",
                "datetime" => "DATETIME",
                "decimal" => "DECIMAL(18,2)",
                "float" => "FLOAT",
                "money" => "MONEY",
                _ => "NVARCHAR(255)"
            };
        }
        public static void Generate(string tableName)
        {
            clsGenerateFolder.CreateFolder("MainFolder", "StoredProcedureCode");

            string cs = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            string className = tableName.EndsWith("s")
               ? tableName[..^1]
               : tableName;

            var columns = clsColumnInfo.GetColumns(cs, tableName);

            if (!columns.Any()) return;

            var idCol = columns.FirstOrDefault(c => c.IsPrimaryKey) ?? columns[0];
            string table = tableName;
            StringBuilder sb = new StringBuilder();

            string columnNames = string.Join(", ", columns.Select(c => c.Name));
            string paramNames = string.Join(", ", columns.Select(c => "@" + c.Name));
            string updateSet = string.Join(", ", columns.Where(c => !c.IsPrimaryKey)
                                                          .Select(c => $"{c.Name} = @{c.Name}"));

            // ================= INSERT =================
            sb.AppendLine($"-- ===================================");
            sb.AppendLine($"-- Add stored procedure for {className}");
            sb.AppendLine($"-- ===================================");

            sb.AppendLine($"CREATE PROCEDURE sp_AddNew{tableName}");

            sb.AppendLine(string.Join(",\n",
                columns
                    .Where(c => !c.IsIdentity)
                    .Select(c => $"    @{c.Name} {SqlType(c.SqlType)}")
            ) + ",");

            sb.AppendLine("    @NewId INT OUTPUT");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine("    SET NOCOUNT ON;");

            sb.AppendLine($"    INSERT INTO {table} (" +
                string.Join(", ",
                    columns.Where(c => !c.IsIdentity).Select(c => c.Name)
                ) + ")");

            sb.AppendLine($"    VALUES (" +
                string.Join(", ",
                    columns.Where(c => !c.IsIdentity).Select(c => "@" + c.Name)
                ) + ");");

            sb.AppendLine("    SET @NewId = SCOPE_IDENTITY();");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            // ================= SAFE UPDATE =================
            sb.AppendLine($"-- ===================================");
            sb.AppendLine($"-- Update stored procedure for {className}");
            sb.AppendLine($"-- ===================================");

            sb.AppendLine($"CREATE PROCEDURE sp_Update{table}");

            sb.AppendLine(string.Join(",\n",
                columns.Select(c => $"    @{c.Name} {SqlType(c.SqlType)}")
            ));

            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine("    SET NOCOUNT ON;");

            sb.AppendLine($"    UPDATE {table}");
            sb.AppendLine("    SET");

            sb.AppendLine("        " + string.Join(",\n        ",
                columns
                    .Where(c => !c.IsPrimaryKey)
                    .Select(c => $"{c.Name} = @{c.Name}")
            ));

            sb.AppendLine($"    WHERE {idCol.Name} = @{idCol.Name};");
            sb.AppendLine();
            sb.AppendLine("    IF @@ROWCOUNT = 0");
            sb.AppendLine("        RETURN 0;");
            sb.AppendLine();
            sb.AppendLine("    RETURN 1;");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");


            // ================= DELETE =================
            sb.AppendLine($"-- ===================================");
            sb.AppendLine($"-- Delete stored procedure for {className}");
            sb.AppendLine($"-- ===================================");
            sb.AppendLine($"CREATE PROCEDURE sp_Delete{className}");
            sb.AppendLine($"    @{idCol.Name} {SqlType(idCol.SqlType)}");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine("Set Nocount on;");
            sb.AppendLine($"    DELETE FROM {table} WHERE {idCol.Name} = @{idCol.Name};");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            // ================= SELECT BY ID =================
            sb.AppendLine($"-- ===================================");
            sb.AppendLine($"-- Select by ID stored procedure for {className}");
            sb.AppendLine($"-- ===================================");
            sb.AppendLine($"CREATE PROCEDURE sp_Get{className}ById");
            sb.AppendLine($"    @{idCol.Name} {SqlType(idCol.SqlType)}");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine("Set Nocount on;");
            sb.AppendLine($"    SELECT {columnNames}" +
                $" FROM {table} WHERE {idCol.Name} = @{idCol.Name};");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            // ================= SELECT ALL =================
            sb.AppendLine($"-- ===================================");
            sb.AppendLine($"-- Select all stored procedure for {className}");
            sb.AppendLine($"-- ===================================");
            sb.AppendLine($"CREATE PROCEDURE sp_GetAll{className}");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine("Set Nocount on;");
            sb.AppendLine($"    SELECT {columnNames}" +
                $" FROM {table};");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            File.WriteAllText($@"C:\MainFolder\StoredProcedureCode\SP_{tableName}.sql", sb.ToString());

        }
    }
}
