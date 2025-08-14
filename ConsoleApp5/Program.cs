
using System;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace ConsoleApp5
{
    class Program
    {
        static void Main(string[] args)
        {



            
             var carRepo = new CarRepository();
             
             Guid carId = Guid.NewGuid();
             Guid modelId = Guid.Parse("5381b639-db62-4099-aa5e-be1dfe0ef394");
             
             var car = new Car()
             {
                 CarId = carId,
                 ModelId = modelId,
                 VIN = "VIN-TEST-001",
                 ModelYear = 2020
             };


             var s = JsonConvert.SerializeObject(car); 
             Console.WriteLine(s);
             var car2 = JsonConvert.DeserializeObject<Car>(s);
             Console.WriteLine(car2.VIN);


             //
// // insert method
//
//             
//             carRepo.Insert(car);
//
// // getSingle method
//
//             Console.WriteLine("getSingle example");
//             var single = carRepo.GetSingle(carId);
//             if (single != null)
//             {
//                 Console.WriteLine($"Car ID: {single.CarId}");
//                 Console.WriteLine($"Model ID: {single.ModelId}");
//                 Console.WriteLine($"Model Name: {single.ModelName}");
//                 Console.WriteLine($"VIN: {single.VIN}");
//                 Console.WriteLine($"Year: {single.ModelYear}");
//             }
//             else
//             {
//                 Console.WriteLine("Car not found.");
//             }
//
// // update method
//
//             Console.WriteLine("\n=============== update example");
//             car.VIN = "VIN-UPDATED-001";
//             car.ModelYear = 2024;
//             carRepo.Update(car);
//
//             var updated = carRepo.GetSingle(carId);
//             if (updated != null)
//             {
//                 Console.WriteLine($"Updated VIN: {updated.VIN}");
//                 Console.WriteLine($"Updated Year: {updated.ModelYear}");
//             }
//             else
//             {
//                 Console.WriteLine("Update check failed.");
//             }
//
// // get method
//
//            
//             carRepo.Get();
//
// // delete method
//
//           
//             carRepo.Delete(carId);
//
//             var deleted = carRepo.GetSingle(carId);
//             if (deleted == null)
//             {
//                 Console.WriteLine("Car record deleted.");
//             }
//             else
//             {
//                 Console.WriteLine("Delete failed.");
//             }
//
//             




             //     PARTMANUFACTURER PARTMANUFACTURER PARTMANUFACTURER PARTMANUFACTURER
//             var partManufacturerRepo = new PartManufacturerRepository();
//
//             Guid partId = Guid.Parse("a6c36f83-73ba-42ce-9a8f-3ef9019b988d");
//             Guid manufacturerId = Guid.Parse("6077571c-5bb1-4c8c-928c-1ba3bb9e8e5b");
//
//             var partManufacturer = new PartManufacturer()
//             {
//                 PartId = partId,
//                 ManufacturerId = manufacturerId,
//                 SKU = "SKU-0001"
//             };
//
// // insert method
//
//             Console.WriteLine("\n=============== insert example");
//             partManufacturerRepo.Insert(partManufacturer);
//
// // getSingle method
//
//             Console.WriteLine("\n=============== getSingle example");
//             var single = partManufacturerRepo.GetSingle(partId, manufacturerId);
//             if (single != null)
//             {
//                 Console.WriteLine($"Part ID: {single.PartId}");
//                 Console.WriteLine($"Manufacturer ID: {single.ManufacturerId}");
//                 Console.WriteLine($"SKU: {single.SKU}");
//             }
//             else
//             {
//                 Console.WriteLine("PartManufacturer not found.");
//             }
//
// // update method
//
//             Console.WriteLine("\n=============== update example");
//             partManufacturer.SKU = "SKU-UPDATED-001";
//             partManufacturerRepo.Update(partManufacturer);
//
//             var updated = partManufacturerRepo.GetSingle(partId, manufacturerId);
//             if (updated != null)
//             {
//                 Console.WriteLine($"Updated SKU: {updated.SKU}");
//             }
//             else
//             {
//                 Console.WriteLine("Update check failed.");
//             }
//
// // get method
//
//             Console.WriteLine("\n=============== get all example");
//             partManufacturerRepo.Get();
//
// // delete method
//
//             Console.WriteLine("\n=============== delete example");
//             partManufacturerRepo.Delete(partId, manufacturerId);
//
//             var deleted = partManufacturerRepo.GetSingle(partId, manufacturerId);
//             if (deleted == null)
//             {
//                 Console.WriteLine("PartManufacturer deleted.");
//             }
//             else
//             {
//                 Console.WriteLine("Delete failed.");
//             }






             //
             //CUSTOMEREPOSITORY CUSTOMEREPOSITORY CUSTOMEREPOSITORY CUSTOMEREPOSITORY
//             var customerRepo = new CustomerRepository();
//             
//             Guid customerId = Guid.NewGuid();
//
//             var customer = new Customer()
//             {
//                 CustomerId = customerId,
//                 FirstName = "Vincenzo",
//                 LastName = "Corleone",
//                 Email = "v.corleone@mafia.com"
//             };
//
// // insert method
//
//             Console.WriteLine("\n=============== insert example");
//             customerRepo.Insert(customer);
//
// // getSingle method
//
//             Console.WriteLine("\n=============== getSingle example");
//             var single = customerRepo.GetSingle(customerId);
//             if (single != null)
//             {
//                 Console.WriteLine($"Customer ID: {single.CustomerId}");
//                 Console.WriteLine($"First Name: {single.FirstName}");
//                 Console.WriteLine($"Last Name: {single.LastName}");
//                 Console.WriteLine($"Email: {single.Email}");
//             }
//             else
//             {
//                 Console.WriteLine("Customer not found.");
//             }
//
// // update method
//
//             Console.WriteLine("\n=============== update example");
//             customer.Email = "vincenzo.corleone@famiglia.net";
//             customerRepo.Update(customer);
//
//             var updated = customerRepo.GetSingle(customerId);
//             if (updated != null)
//             {
//                 Console.WriteLine($"Updated Email: {updated.Email}");
//             }
//             else
//             {
//                 Console.WriteLine("Update check failed.");
//             }
//
// // get method
//
//             Console.WriteLine("\n=============== get all example");
//             customerRepo.Get();
//
// // delete method
//
//             Console.WriteLine("\n=============== delete example");
//             customerRepo.Delete(customerId);
//
//             var deleted = customerRepo.GetSingle(customerId);
//             if (deleted == null)
//             {
//                 Console.WriteLine("Customer deleted.");
//             }
//             else
//             {
//                 Console.WriteLine("Delete failed.");
//             }
//








             // SALEREPOSITORY SALEREPOSITORY SALEREPOSITORY SALEREPOSITORY 
             // var saleRepo = new SaleRepository();
             //
             // Guid saleId = Guid.NewGuid();
             // Guid carId = Guid.Parse("19c7f8ae-061e-4730-ba63-bfb193c8d622");
             // Guid customerId = Guid.Parse("d1fe12e7-fec0-42a5-b7ce-f17730de8be5");
             //
             // var sale = new Sale()
             // {
             //     SaleId = saleId,
             //     CarId = carId,
             //     CustomerId = customerId,
             //     SaleDate = DateTime.Today,
             //     SalePrice = 14500.00m
             // };
             //
             // // insert method
             //
             // saleRepo.Insert(sale);
             //
             // // getSingle method
             //
             // Console.WriteLine("\n=============== getSingle example");
             // var single = saleRepo.GetSingle(saleId);
             // if (single != null)
             // {
             //     Console.WriteLine($"Sale ID: {single.SaleId}");
             //     Console.WriteLine($"Car ID: {single.CarId}");
             //     Console.WriteLine($"Customer ID: {single.CustomerId}");
             //     Console.WriteLine($"Sale Date: {single.SaleDate}");
             //     Console.WriteLine($"Sale Price: {single.SalePrice}");
             // }
             // else
             // {
             //     Console.WriteLine("Sale not found.");
             // }
             //
             // // update method
             //
             // Console.WriteLine("\n=============== update example");
             // sale.SalePrice = 15200.00m;
             // saleRepo.Update(sale);
             //
             // var updated = saleRepo.GetSingle(saleId);
             // if (updated != null)
             // {
             //     Console.WriteLine($"Updated Sale Price: {updated.SalePrice}");
             // }
             // else
             // {
             //     Console.WriteLine("Update check failed.");
             // }
             //
             // // get method
             //
             // Console.WriteLine("\n=============== get all example");
             // saleRepo.Get();
             //
             // // delete method
             //
             // Console.WriteLine("\n=============== delete example");
             // saleRepo.Delete(saleId);
             //
             // var deleted = saleRepo.GetSingle(saleId);
             // if (deleted == null)
             // {
             //     Console.WriteLine("Sale record deleted.");
             // }
             // else
             // {
             //     Console.WriteLine("Delete failed.");
             // }







             // SERIVCERECORDREPOSITORY SERIVCERECORDREPOSITORY SERIVCERECORDREPOSITORY SERIVCERECORDREPOSITORY 
             // var serviceRecordrepo = new ServiceRecordRepository();
             //
             // Guid serviceRecordId = Guid.NewGuid();
             // Guid carId = Guid.Parse("3ac200e3-abbe-47f5-82d6-bd152f87777e");
             // Guid serviceCenterId = Guid.Parse("8dfc976c-cdde-4842-a2a8-0f2569ab3e5d");
             //
             // var serviceRecord = new ServiceRecord()
             // {
             //     ServiceCenterId = serviceCenterId,
             //     CarId = carId,
             //     ServiceRecordId = serviceRecordId,
             //     ServiceDate = DateTime.Now,
             //     Description = "No change needed. Test."
             // };
             //
             // // Insert method 
             //
             // Console.WriteLine("=============== insert example");
             // serviceRecordrepo.Insert(serviceRecord);
             //
             // // GetSingle method
             //
             // var single = serviceRecordrepo.GetSingle(serviceRecordId);
             // if (single != null)
             // {
             //     Console.WriteLine($"Service Record ID: {single.ServiceRecordId}");
             //     Console.WriteLine($"Car ID: {single.CarId}");
             //     Console.WriteLine($"Service Date: {single.ServiceDate}");
             //     Console.WriteLine($"Description: {single.Description}");
             // }
             // else
             // {
             //     Console.WriteLine($"Record not found");
             // }
             //
             // // update method 
             //
             // serviceRecord.Description = "New Test. Checking."; 
             // serviceRecordrepo.Update(serviceRecord);
             // var updated = serviceRecordrepo.GetSingle(serviceRecordId);
             // if (updated != null)
             // {
             //     Console.WriteLine($"New description: {updated.Description}");
             // }
             // else
             // {
             //     Console.WriteLine($"Didn't go through");
             // }
             //
             // // get method
             //
             // serviceRecordrepo.Get();
             //
             // // delete method
             //
             // Guid serviceRecordIdToDelete = Guid.Parse("abde7c75-aab2-432b-b6c3-265ee3ce6f90");
             // serviceRecordrepo.Delete(serviceRecordIdToDelete);
             //
             // var deleted = serviceRecordrepo.GetSingle(serviceRecordIdToDelete);
             // if (deleted == null)
             // {
             //     Console.WriteLine($"Record deleted");
             // }
             // else
             // {
             //     Console.WriteLine($"Didn't go through");
             // }
             //


//           
        }
    }
}