
//Scaffold-DbContext "Data Source=(localdb)\ProjectModels;Initial Catalog=DB_SHOP;Integrated Security=True;Pooling=False;Connect Timeout=30" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context Database -f -Project EF_SHOP -StartupProject EF_SHOP

using EF_SHOP.Models;

var csvToDatabase = new CSVtoDatabase();
var filePath = @"C:\Users\frest\Downloads\ef3\Inventory_TIER_1_v2.csv";

var db = new Database();

csvToDatabase.ReadFromCSV(filePath, db);

var products = db.Products.ToList();


