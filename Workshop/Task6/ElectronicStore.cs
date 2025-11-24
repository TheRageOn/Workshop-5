using System;
using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Device added to store.\n");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine("Device removed from store.\n");
    }

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("----- DEVICE DETAILS -----");

        foreach (var device in devices)
        {
            device.ShowInfo();

            // Downcasting for child-specific behavior
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();
            }

            Console.WriteLine();
        }
    }
}
