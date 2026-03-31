using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace EF_SHOP.Models;

public class CSVtoDatabase
{
    public int Code { get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public bool Avaliability { get; set; }
    public int Amount { get; set; }


    private int ParseAmount(string amount)
    {
        if (amount.IsNullOrEmpty())
        {
            return 0;
        }

        if (!amount.All(Char.IsDigit))
        {
            var parsedAmountStr = "";
            foreach (char c in amount)
            {
                if (char.IsDigit(c))
                {
                    parsedAmountStr += c;
                }
            }
            if (parsedAmountStr.IsNullOrEmpty())
            {
                return 0;
            }
            return int.Parse(parsedAmountStr);
        }
        return int.Parse(amount);
    }

    public int SafeParseInt(string value)
    {
        if (value.IsNullOrEmpty())
        {
            return 0;
        }
        if (!value.All(Char.IsDigit))
        {
            var parsedValueStr = "";
            foreach (char c in value)
            {
                if (char.IsDigit(c))
                {
                    parsedValueStr += c;
                }
            }
            if (parsedValueStr.IsNullOrEmpty())
            {
                return 0;
            }
            return int.Parse(parsedValueStr);
        }
        return int.Parse(value);
    }


    public decimal SafeParseDecimal(string value)
    {
        if (value.IsNullOrEmpty())
        {
            return 0;
        }
        if (!value.All(c => char.IsDigit(c) || c == '.' || c == ','))
        {
            var parsedValueStr = "";
            foreach (char c in value)
            {
                if (char.IsDigit(c) || c == '.' || c == ',')
                {
                    parsedValueStr += c;
                }
            }
            if (parsedValueStr.IsNullOrEmpty())
            {
                return 0;
            }
            return decimal.Parse(parsedValueStr);
        }
        return decimal.Parse(value);
    }

    public void ReadFromCSV(string filePath, Database db)
    {
        //0. 1070680008  --Code
        //1.
        //2. 15 - 055
        //3. 84.95 --PriceForSale
        //4. 61.58 --PriceDealer
        //5.Works Connection Aluminum Frame Guards --Name
        //6. 1 --Amount
        //7. 1 --Amount
        //8.   --Amount
        //9. 0.754 --Weight
        //10. 12.25 --Depth
        //11. 11.25 --Height
        //12. 1.00  --Width
        //13.
        //14.https://images.rockymountainatvmc.com/images/prod/400/w/wor_18_alu_fra_gua-1070680008.jpg
        //15.Works Connection --Brand
        //16.
        //17.
        //18.N
        //19.N
        //20.N
        //21.N
        //22.
        //23. 79.95
        //24. 10.00
        //25.Standard
        var lines = File.ReadLines(filePath);
        int batchSize = 500; 
        int currentBatchCount = 0;
        db.ChangeTracker.AutoDetectChangesEnabled = false;

        var existingBrands = db.Brands.ToDictionary(b => b.Name, b => b);
        var existingProducts = db.Products.ToDictionary(p => p.Code, p => p);

        foreach (var line in lines.Skip(1)) // Skip header
        {
            var values = line.Split(',');
            //int i = 0;
            //foreach (var value in values)
            //{
            //    Console.WriteLine($"{i}. {value}");
            //    i++;

            //}
            //break;

            var code = long.Parse(values[0]);

            var priceForSale = decimal.Parse(values[3]);
            var priceDealer = decimal.Parse(values[4]);

            var name = values[5];

            var amount = ParseAmount(values[6]) + ParseAmount(values[7]) + ParseAmount(values[8]);

            var weight = SafeParseDecimal(values[9]);
            var depth = SafeParseDecimal(values[10]);
            var height = SafeParseDecimal(values[11]);
            var width = SafeParseDecimal(values[12]);

            var brandName = values[15];

            var readProduct = new Product()
            {
                Name = name,
                Code = code,
                PriceForSale = priceForSale,
                PriceDealer = priceDealer,
                Depth = depth,
                Height = height,
                Width = width,
                Weight = weight,
                Amount = amount,
                Brand = new Brand() { Name = brandName },
            };

            if (existingProducts.ContainsKey(readProduct.Code))
            {
                var existingBrand = existingBrands[brandName];
                var productToCheck = new Product()
                {
                    Name = name,
                    Code = code,
                    PriceForSale = priceForSale,
                    PriceDealer = priceDealer,
                    Depth = depth,
                    Height = height,
                    Width = width,
                    Weight = weight,
                    Amount = amount,
                    Brand = existingBrand,
                };

                if (productToCheck.Name != existingProducts[readProduct.Code].Name ||
                    productToCheck.PriceForSale != existingProducts[readProduct.Code].PriceForSale ||
                    productToCheck.PriceDealer != existingProducts[readProduct.Code].PriceDealer ||
                    productToCheck.Depth != existingProducts[readProduct.Code].Depth ||
                    productToCheck.Height != existingProducts[readProduct.Code].Height ||
                    productToCheck.Width != existingProducts[readProduct.Code].Width ||
                    productToCheck.Weight != existingProducts[readProduct.Code].Weight ||
                    productToCheck.Amount != existingProducts[readProduct.Code].Amount ||
                    productToCheck.Brand.Name != existingProducts[readProduct.Code].Brand.Name)
                {
                    db.Products.Remove(existingProducts[readProduct.Code]);
                    db.Products.Add(productToCheck);
                    Console.WriteLine($"Updating product: {productToCheck.Name}, Code: {productToCheck.Code}, BrandName: {productToCheck.Brand.Name}");
                }

                continue; // Skip if product with the same code already exists
            }

            if (existingBrands.ContainsKey(brandName))
            {
                var existingBrand = existingBrands[brandName];
                var productToAdd = new Product()
                {
                    Name = name,
                    Code = code,
                    PriceForSale = priceForSale,
                    PriceDealer = priceDealer,
                    Depth = depth,
                    Height = height,
                    Width = width,
                    Weight = weight,
                    Amount = amount,
                    Brand = existingBrand,
                };
                Console.WriteLine($"Adding product: {productToAdd.Name}, Code: {productToAdd.Code}, BrandName: {productToAdd.Brand.Name}");
                db.Products.Add(productToAdd);
                currentBatchCount++;

                if (currentBatchCount % batchSize == 0)
                {
                    db.SaveChanges();
                    db.ChangeTracker.Clear();
                    existingBrands = db.Brands.ToDictionary(b => b.Name, b => b);
                    currentBatchCount = 0;
                }

                //db.SaveChanges();
                continue; // Skip to next line after adding product with existing brand
            }

            var brand = new Brand() { Name = brandName };
            db.Brands.Add(brand);
            existingBrands[brandName] = brand; // Adding new brand to the dictionary to avoid duplicates in the future

            var product = new Product()
            {
                Name = name,
                Code = code,
                PriceForSale = priceForSale,
                PriceDealer = priceDealer,
                Depth = depth,
                Height = height,
                Width = width,
                Weight = weight,
                Amount = amount,
                Brand = brand,
            };

            Console.WriteLine($"Adding product: {product.Name}, Code: {product.Code}, BrandName: {product.Brand.Name}");
            //Console.WriteLine(brandName);
            //db.SaveChanges();
            currentBatchCount++;
            db.Products.Add(product);

            if (currentBatchCount % batchSize == 0)
            {
                currentBatchCount = 0;
                db.SaveChanges();
                db.ChangeTracker.Clear();
                existingBrands = db.Brands.ToDictionary(b => b.Name, b => b);
            }
        }
        db.SaveChanges();
        db.ChangeTracker.AutoDetectChangesEnabled = true;
    }

}
