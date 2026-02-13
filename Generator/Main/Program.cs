
using Generate_Busniess_Layer;
using Generate_Data_Access_Layer;
using Generate_Stored_Procedure;
using Global;
using System.Security;

class Program
{
    static void Main()
    {

        clsGenerateFolder.CreateFolder("MainFolder");

        string tableName = ReadTableName();

        GenerateDataBaseCode(tableName);

        GenerateBusniessLayerCode(tableName);

        GenerateStoredProcedureCode(tableName);

        Console.WriteLine("Code generated Succesfully");
    }

    static string ReadTableName()
    {
        string tableName = "";

        do
        {
            Console.WriteLine("please enter table name ?\n");
            tableName= Console.ReadLine().Trim();
           
        }while(string.IsNullOrEmpty(tableName));


        return tableName;
    }

    static void GenerateDataBaseCode(string tableName)
    {
      
       clsGenerateDataBase.Generate(tableName);
    }

    static void GenerateBusniessLayerCode(string tableName)
    {

        clsGenerateBusniess.Generate(tableName);
    }

    static void GenerateStoredProcedureCode(string tableName)
    {

        clsGenerateSP.Generate(tableName);
    }


}

   

