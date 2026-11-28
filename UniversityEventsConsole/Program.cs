using System;

namespace UniversityEventsConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            EventManager manager = new EventManager();
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== Universitet Tədbirlərinin İdarə Edilməsi ===");
                Console.WriteLine("1. Yeni tədbir əlavə et");
                Console.WriteLine("2. Bütün tədbirləri göstər");
                Console.WriteLine("3. ID-yə görə tədbir tap");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçiminiz: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        HandleAddEvent(manager);
                        break;
                    case "2":
                        HandleListEvents(manager);
                        break;
                    case "3":
                        HandleFindEvent(manager);
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }
            }
        }

        static void HandleAddEvent(EventManager manager)
        {
            try
            {
                Console.Write("Tədbirin adı: ");
                string name = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new InvalidEventException("Tədbirin adı boş ola bilməz.");
                }

                Console.Write("Tədbirin tarixi (məs: 2026-12-15 14:00): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
                {
                    throw new FormatException("Tarix formatı düzgün daxil edilməyib.");
                }

                Console.Write("Maksimum iştirakçı sayı: ");
                if (!int.TryParse(Console.ReadLine(), out int maxParticipants))
                {
                    throw new FormatException("İştirakçı sayı rəqəm olmalıdır.");
                }

                manager.AddEvent(name, date, maxParticipants);
                Console.WriteLine("Uğurlu: Tədbir əlavə edildi.");
            }
            catch (InvalidEventException ex)
            {
                Console.WriteLine($"Validasiya xətası: {ex.Message}");
                FileLogger.Log("Add Event", $"Error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format xətası: {ex.Message}");
                FileLogger.Log("Add Event", $"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gözlənilməz xəta: {ex.Message}");
                FileLogger.Log("Add Event", $"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("-> Tədbir əlavə etmə əməliyyatı tamamlandı.");
            }
        }

        static void HandleListEvents(EventManager manager)
        {
            try
            {
                var events = manager.GetAllEvents();
                if (events.Count == 0)
                {
                    Console.WriteLine("Siyahıda heç bir tədbir yoxdur.");
                    return;
                }

                foreach (var ev in events)
                {
                    Console.WriteLine(ev);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                FileLogger.Log("List Events", $"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("-> Siyahılama əməliyyatı tamamlandı.");
            }
        }

        static void HandleFindEvent(EventManager manager)
        {
            try
            {
                Console.Write("Axtarılan tədbirin ID-si: ");
                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out int id))
                {
                    throw new FormatException("ID yalnız tam rəqəm ola bilər.");
                }

                var ev = manager.GetEventById(id);
                Console.WriteLine("Tapıldı: " + ev);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Daxiletmə xətası: {ex.Message}");
                FileLogger.Log("Find Event", $"Error: {ex.Message}");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"Axtarış nəticəsi: {ex.Message}");
                FileLogger.Log("Find Event", "Error: Event not found");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gözlənilməz xəta: {ex.Message}");
                FileLogger.Log("Find Event", $"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("-> Axtarış əməliyyatı tamamlandı.");
            }
        }
    }
}