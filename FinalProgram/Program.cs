using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

class FinalProgram
{
    static string dataFolder = "Data";
    static string recordsFile = Path.Combine(dataFolder, "records.txt");
    static string auditFile = Path.Combine(dataFolder, "auditlog.txt");

    static void Main(string[] args)
    {
        InitializeStorage();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== VEHICLE SERVICE RECORD SYSTEM =====");
            Console.WriteLine("1. Add Record");
            Console.WriteLine("2. View Records");
            Console.WriteLine("3. Search Record");
            Console.WriteLine("4. Update Record");
            Console.WriteLine("5. Soft Delete Record");
            Console.WriteLine("6. Generate Revenue Report");
            Console.WriteLine("7. Hard Delete Record");
            Console.WriteLine("8. Exit");
            Console.Write("Select option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddRecord();
                    break;
                case "2":
                    ViewRecords();
                    break;
                case "3":
                    SearchRecord();
                    break;
                case "4":
                    UpdateRecord();
                    break;
                case "5":
                    SoftDeleteRecord();
                    break;
                case "6":
                    GenerateRevenueReport();
                    break;
                case "7":
                    HardDeleteRecord();
                    break;
                case "8":
                    Console.WriteLine("Exiting...");
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    Pause();
                    break;
            }
        }
    }

    // Initialize Storage
    static void InitializeStorage()
    {
        try
        {
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }

            if (!File.Exists(recordsFile))
            {
                File.Create(recordsFile).Close();
            }

            if (!File.Exists(auditFile))
            {
                File.Create(auditFile).Close();
            }

            LogAction("SYSTEM", "Storage initialized.");
        }
        catch (Exception ex)
        {
            LogAction("ERROR", ex.Message);
        }
    }

    // Add Record
    static void AddRecord()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("===== ADD RECORD =====");

            Console.Write("Owner Name: ");
            string ownerName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ownerName))
            {
                Console.WriteLine("Owner name cannot be empty.");
                Pause();
                return;
            }

            Console.Write("Vehicle Plate Number: ");
            string plateNo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(plateNo))
            {
                Console.WriteLine("Plate number cannot be empty.");
                Pause();
                return;
            }

            // Check duplicate plate number
            List<string> existingRecords = File.ReadAllLines(recordsFile).ToList();

            foreach (string line in existingRecords)
            {
                string[] parts = line.Split('|');

                if (parts.Length > 2 &&
                    parts[2].Equals(plateNo, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Plate number already exists.");
                    Pause();
                    return;
                }
            }

            Console.Write("Vehicle Type: ");
            string vehicleType = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(vehicleType))
            {
                Console.WriteLine("Vehicle type cannot be empty.");
                Pause();
                return;
            }

            Console.Write("Service Type: ");
            string serviceType = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(serviceType))
            {
                Console.WriteLine("Service type cannot be empty.");
                Pause();
                return;
            }

            Console.Write("Service Cost: ");

            if (!double.TryParse(Console.ReadLine(), out double serviceCost))
            {
                Console.WriteLine("Invalid service cost.");
                Pause();
                return;
            }

            int recordId = GenerateRecordId();

            string createdAt =
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string updatedAt = createdAt;

            bool isActive = true;

            string rawData =
                $"{recordId}|{ownerName}|{plateNo}|{vehicleType}|{serviceType}|{serviceCost}|{createdAt}|{updatedAt}|{isActive}";

            string checksum = GenerateChecksum(rawData);

            string finalRecord = rawData + "|" + checksum;

            File.AppendAllText(recordsFile,
                finalRecord + Environment.NewLine);

            LogAction("ADD",
                $"Record ID {recordId} added.");

            Console.WriteLine("Record added successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            LogAction("ERROR", ex.Message);
        }

        Pause();
    }

    // View Records
    static void ViewRecords()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("===== ACTIVE VEHICLE RECORDS =====");

            List<string> records =
                File.ReadAllLines(recordsFile).ToList();

            bool found = false;

            foreach (string line in records)
            {
                string[] p = line.Split('|');

                if (p.Length >= 10 && p[8] == "True")
                {
                    Console.WriteLine("----------------------------------");
                    Console.WriteLine("Record ID: " + p[0]);
                    Console.WriteLine("Owner Name: " + p[1]);
                    Console.WriteLine("Plate Number: " + p[2]);
                    Console.WriteLine("Vehicle Type: " + p[3]);
                    Console.WriteLine("Service Type: " + p[4]);
                    Console.WriteLine("Service Cost: ₱" + p[5]);
                    Console.WriteLine("Created At: " + p[6]);
                    Console.WriteLine("Updated At: " + p[7]);

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No active records found.");
            }

            LogAction("READ", "Viewed records.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            LogAction("ERROR", ex.Message);
        }

        Pause();
    }

    // Search Record
    static void SearchRecord()
    {
        try
        {
            Console.Clear();
            Console.Write("Enter Plate Number to Search: ");
            string searchPlate = Console.ReadLine();

            List<string> records =
                File.ReadAllLines(recordsFile).ToList();

            bool found = false;

            foreach (string line in records)
            {
                string[] p = line.Split('|');

                if (p.Length >= 10 &&
                    p[2].Contains(searchPlate,
                    StringComparison.OrdinalIgnoreCase) &&
                    p[8] == "True")
                {
                    Console.WriteLine("----------------------------------");
                    Console.WriteLine("Record ID: " + p[0]);
                    Console.WriteLine("Owner Name: " + p[1]);
                    Console.WriteLine("Plate Number: " + p[2]);
                    Console.WriteLine("Vehicle Type: " + p[3]);
                    Console.WriteLine("Service Type: " + p[4]);
                    Console.WriteLine("Service Cost: ₱" + p[5]);

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching record found.");
            }

            LogAction("READ",
                $"Searched record: {searchPlate}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            LogAction("ERROR", ex.Message);
        }

        Pause();
    }

    // Update Record
    static void UpdateRecord()
    {
        try
        {
            Console.Clear();
            Console.Write("Enter Record ID to Update: ");
            string id = Console.ReadLine();

            List<string> records =
                File.ReadAllLines(recordsFile).ToList();

            for (int i = 0; i < records.Count; i++)
            {
                string[] p = records[i].Split('|');

                if (p[0] == id)
                {
                    Console.Write("New Owner Name: ");
                    p[1] = Console.ReadLine();

                    Console.Write("New Vehicle Type: ");
                    p[3] = Console.ReadLine();

                    Console.Write("New Service Type: ");
                    p[4] = Console.ReadLine();

                    Console.Write("New Service Cost: ");
                    p[5] = Console.ReadLine();

                    p[7] =
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    string rawData =
                        $"{p[0]}|{p[1]}|{p[2]}|{p[3]}|{p[4]}|{p[5]}|{p[6]}|{p[7]}|{p[8]}";

                    p[9] = GenerateChecksum(rawData);

                    records[i] = string.Join("|", p);

                    File.WriteAllLines(recordsFile, records);

                    Console.WriteLine("Record updated successfully!");

                    LogAction("UPDATE",
                        $"Record ID {id} updated.");

                    Pause();
                    return;
                }
            }

            Console.WriteLine("Record not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            LogAction("ERROR", ex.Message);
        }

        Pause();
    }

    // Soft Delete
    static void SoftDeleteRecord()
    {
        try
        {
            Console.Clear();
            Console.Write("Enter Record ID to Soft Delete: ");
            string id = Console.ReadLine();

            List<string> records =
                File.ReadAllLines(recordsFile).ToList();

            for (int i = 0; i < records.Count; i++)
            {
                string[] p = records[i].Split('|');

                if (p[0] == id)
                {
                    p[8] = "False";

                    p[7] =
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    records[i] = string.Join("|", p);

                    File.WriteAllLines(recordsFile, records);

                    Console.WriteLine("Record soft deleted.");

                    LogAction("DELETE",
                        $"Record ID {id} soft deleted.");

                    Pause();
                    return;
                }
            }

            Console.WriteLine("Record not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            LogAction("ERROR", ex.Message);
        }

        Pause();
    }

    // Revenue Report
    static void GenerateRevenueReport()
    {
        try
        {
            Console.Clear();

            List<string> records =
                File.ReadAllLines(recordsFile).ToList();

            double totalRevenue = 0;
            int totalServices = 0;

            foreach (string line in records)
            {
                string[] p = line.Split('|');

                if (p.Length >= 10 && p[8] == "True")
                {
                    totalRevenue += Convert.ToDouble(p[5]);
                    totalServices++;
                }
            }

            double average =
                totalServices > 0
                ? totalRevenue / totalServices
                : 0;

            Console.WriteLine("===== REVENUE REPORT =====");
            Console.WriteLine("Total Services: " + totalServices);
            Console.WriteLine("Total Revenue: ₱" + totalRevenue);
            Console.WriteLine("Average Service Cost: ₱" + average);

            LogAction("READ",
                "Generated revenue report.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            LogAction("ERROR", ex.Message);
        }

        Pause();
    }

    // Hard Delete
    static void HardDeleteRecord()
    {
        try
        {
            Console.Clear();
            Console.Write("Enter Record ID to Hard Delete: ");
            string id = Console.ReadLine();

            List<string> records =
                File.ReadAllLines(recordsFile).ToList();

            int removed =
                records.RemoveAll(r => r.StartsWith(id + "|"));

            File.WriteAllLines(recordsFile, records);

            if (removed > 0)
            {
                Console.WriteLine("Record permanently deleted.");

                LogAction("DELETE",
                    $"Record ID {id} hard deleted.");
            }
            else
            {
                Console.WriteLine("Record not found.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            LogAction("ERROR", ex.Message);
        }

        Pause();
    }

    // Generate Unique Record ID
    static int GenerateRecordId()
    {
        try
        {
            List<string> lines =
                File.ReadAllLines(recordsFile).ToList();

            if (lines.Count == 0)
            {
                return 1;
            }

            int maxId = 0;

            foreach (string line in lines)
            {
                string[] p = line.Split('|');

                if (int.TryParse(p[0], out int id))
                {
                    if (id > maxId)
                    {
                        maxId = id;
                    }
                }
            }

            return maxId + 1;
        }
        catch
        {
            return 1;
        }
    }

    // Generate Checksum
    static string GenerateChecksum(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes =
                sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(input));

            StringBuilder builder =
                new StringBuilder();

            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }

            return builder.ToString();
        }
    }

    // Audit Logger
    static void LogAction(string action, string details)
    {
        try
        {
            string log =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {action} | {details}";

            File.AppendAllText(
                auditFile,
                log + Environment.NewLine);
        }
        catch
        {
            Console.WriteLine("Failed to write log.");
        }
    }

    // Pause
    static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}