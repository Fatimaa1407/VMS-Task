using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7.Models
{
    internal class Garage
    {
        private List<Vehicle> allVehicles = new List<Vehicle>();
        public void AddVehicle(Vehicle vehicle)
        {
            allVehicles.Add(vehicle);
        }

        public void ShowAllVehicles()
        {
            foreach (var vehicle in allVehicles)
            {
                vehicle.GetInfo();
                Console.WriteLine("-------------------");
            }
        }
    }
}
