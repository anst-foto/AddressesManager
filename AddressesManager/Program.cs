using System;
using System.Linq;
using AddressesManager;

var path = @"C:\Programming\AddressesManager\addresses.db";
var db = new DbContext($"Data Source={path};");
var addresses = db.GetAddresses()?.ToList();
addresses?.ForEach(Console.WriteLine);