using System;
using System.Collections.Generic;

namespace UniversityEventsConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            EventService eventService = new EventService();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- UNİVERSİTET TƏDBİRLƏRİNİN İDARƏ EDİLMƏSİ ---");
                Console.WriteLine("1. Yeni tədbir əlavə et");
                Console.WriteLine("2. Bütün tədbirləri göstər");
                Console.WriteLine("3. ID-yə görə tədbir tap");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçiminiz: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        HandleAddEvent(eventService);
                        break;
                    case "2":
                        HandleListEvents(eventService);
                        break;
                    case "3":
                        HandleFindEvent(eventService);
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }
            }
        }

        static void HandleAddEvent(EventService service)
        {
            try
            {
                Console.Write("Tədbirin adı: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Tədbirin tarixi (yyyy-MM-dd HH:mm): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime eventDate))
                    throw new FormatException("Tarix formatı yanlışdır.");

                Console.Write("Maksimum iştirakçı sayı: ");
                if (!int.TryParse(Console.ReadLine(), out int maxParticipants))
                    throw new FormatException("İştirakçı sayı rəqəm olmalıdır.");

                var created = service.AddEvent(name, eventDate, maxParticipants);
                Console.WriteLine($"Uğurla əlavə edildi! {created}");
                FileLogger.Log("Add Event", "Success");
            }
            catch (InvalidEventException ex)
            {
                Console.WriteLine($"Validasiya xətası: {ex.Message}");
                FileLogger.Log("Add Event", "Error", ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format xətası: {ex.Message}");
                FileLogger.Log("Add Event", "Error", ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gözlənilməz xəta: {ex.Message}");
                FileLogger.Log("Add Event", "Error", ex.Message);
            }
            finally
            {
                Console.WriteLine("[Əməliyyat tamamlandı]");
            }
        }

        static void HandleListEvents(EventService service)
        {
            try
            {
                var events = service.GetAllEvents();
                if (events.Count == 0)
                {
                    Console.WriteLine("Heç bir tədbir tapılmadı.");
                }
                else
                {
                    foreach (var ev in events)
                        Console.WriteLine(ev);
                }
                FileLogger.Log("List Events", "Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                FileLogger.Log("List Events", "Error", ex.Message);
            }
            finally
            {
                Console.WriteLine("[Siyahılama tamamlandı]");
            }
        }

        static void HandleFindEvent(EventService service)
        {
            try
            {
                Console.Write("Axtarılan tədbirin ID-si: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                    throw new FormatException("ID yalnız tam rəqəm olmalıdır.");

                var ev = service.GetEventById(id);
                Console.WriteLine($"Tapıldı: {ev}");
                FileLogger.Log("Find Event", "Success");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Daxiletmə xətası: {ex.Message}");
                FileLogger.Log("Find Event", "Error", ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
                FileLogger.Log("Find Event", "Error", ex.Message);
            }
            finally
            {
                Console.WriteLine("[Axtarış tamamlandı]");
            }
        }
    }
}