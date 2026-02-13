
using System.Text;
using System.Linq;
using System.Configuration;
using Global;


namespace Generate_Busniess_Layer
{
    public class clsGenerateBusniess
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
        public static void Generate(string tableName)
        {
            clsGenerateFolder.CreateFolder("MainFolder", "BusinessLayerCode");

            string cs = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            string className = tableName.EndsWith("s")
               ? tableName[..^1]
               : tableName;
          
            var columns = clsColumnInfo.GetColumns(cs, tableName);
            if (!columns.Any()) return;

            // Mark first column as primary key automatically
            columns[0].IsPrimaryKey = true;

            StringBuilder code = new StringBuilder();
            string dtoName = $"{className}Dto";
            string dalName = $"cls{className}Data";

            // ================= CLASS =================
            code.AppendLine("using Data_Layer;");
            code.AppendLine();
            code.AppendLine("namespace Presentation_Layer");
            code.AppendLine("{");
            code.AppendLine($"    public class cls{className}");
            code.AppendLine("    {");

            // ================= PROPERTIES =================
            foreach (var col in columns)
                code.AppendLine($"        public {Map(col.SqlType)} {col.Name} {{ get; set; }}");
            code.AppendLine();

            // ================= MODE =================
            code.AppendLine("        public enum enMode { Add = 0, Update = 1 }");
            code.AppendLine("        private enMode Mode;");
            code.AppendLine();

            // ================= DTO PROPERTY =================
            code.AppendLine($"        private {dtoName} {dtoName.Remove(dtoName.Length - 3)}");
            code.AppendLine("        {");
            code.AppendLine("            get");
            code.AppendLine("            {");
            code.Append($"                return new {dtoName}(");
            code.Append(string.Join(", ", columns.Select(c => $"this.{c.Name}")));
            code.AppendLine(");");
            code.AppendLine("            }");
            code.AppendLine("        }");
            code.AppendLine();

            // ================= CONSTRUCTOR =================
            code.AppendLine($"        public cls{className}({dtoName} dto, enMode mode = enMode.Add)");
            code.AppendLine("        {");
            foreach (var col in columns)
                code.AppendLine($"            this.{col.Name} = dto.{col.Name};");
            code.AppendLine("            this.Mode = mode;");
            code.AppendLine("        }");
            code.AppendLine();

            // ================= FIND BY ID =================
            var idCol = columns.First(c => c.IsPrimaryKey);
            code.AppendLine($"        public static cls{className} FindByID({Map(idCol.SqlType)} {idCol.Name})");
            code.AppendLine("        {");

            // Declare local variables only for non-PK columns
            foreach (var col in columns.Where(c => !c.IsPrimaryKey))
            {
                code.AppendLine($"            {Map(col.SqlType)} {col.Name} = default;");
            }

            // Build DTO, using PK from parameter
            code.AppendLine();
            code.AppendLine($"            {dtoName} dto = new {dtoName}(" +
                string.Join(", ", columns.Select(c => c.IsPrimaryKey ? c.Name : c.Name)) +
                ");");

            code.AppendLine();
            code.AppendLine($"            bool isFound = {dalName}.GetById(dto);");
            code.AppendLine("            if (isFound)");
            code.AppendLine($"                return new cls{className}(dto, enMode.Update);");
            code.AppendLine("            return null;");
            code.AppendLine("        }");
            code.AppendLine();
            // ================= ADD =================
            code.AppendLine("        private bool _AddNew()");
            code.AppendLine("        {");
            code.AppendLine($"            this.{idCol.Name} = {dalName}.AddNew({dtoName.Remove(dtoName.Length - 3)});");
            code.AppendLine($"            return this.{idCol.Name} != -1;");
            code.AppendLine("        }");
            code.AppendLine();

            // ================= UPDATE (public!) =================
            code.AppendLine("        public bool Update()");
            code.AppendLine("        {");
            code.AppendLine($"            return {dalName}.Update({dtoName.Remove(dtoName.Length - 3)});");
            code.AppendLine("        }");
            code.AppendLine();

            // ================= SAVE =================
            code.AppendLine("        public bool Save()");
            code.AppendLine("        {");
            code.AppendLine("            switch (Mode)");
            code.AppendLine("            {");
            code.AppendLine("                case enMode.Add:");
            code.AppendLine("                    if (_AddNew())");
            code.AppendLine("                    {");
            code.AppendLine("                        Mode = enMode.Update;");
            code.AppendLine("                        return true;");
            code.AppendLine("                    }");
            code.AppendLine("                    return false;");
            code.AppendLine("                case enMode.Update:");
            code.AppendLine("                    return Update();");
            code.AppendLine("                default:");
            code.AppendLine("                    return false;");
            code.AppendLine("            }");
            code.AppendLine("        }");
            code.AppendLine();

            // ================= DELETE =================
            code.AppendLine($"        public static bool Delete({Map(idCol.SqlType)} {idCol.Name})");
            code.AppendLine("        {");
            code.AppendLine($"            return {dalName}.Delete({idCol.Name});");
            code.AppendLine("        }");
            code.AppendLine();
            // ===============GetAll=============================
            code.AppendLine($"        public static List<{dtoName}> GetAll()");
            code.AppendLine("        {");
            code.AppendLine($"            return {dalName}.GetAll();");
            code.AppendLine("        }");

            code.AppendLine("    }");
            code.AppendLine("}");


            File.WriteAllText($@"C:\MainFolder\BusinessLayerCode\cls{className}.cs", code.ToString());
        }

    }
}
