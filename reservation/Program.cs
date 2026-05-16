
using System;
using System.Collections.Generic;

class Table
{
    public int TableNo;
    public int Capacity;
    public bool IsReserved;
}

class Reservation
{
    public string CustomerName;
    public int TableNo;
    public string Time;
}

class Program
{
    static List<Table> tables = new List<Table>();
    static List<Reservation> reservations = new List<Reservation>();

    static void Main(string[] args)
    {
        // Masalar
        tables.Add(new Table { TableNo = 1, Capacity = 2, IsReserved = false });
        tables.Add(new Table { TableNo = 2, Capacity = 4, IsReserved = false });
        tables.Add(new Table { TableNo = 3, Capacity = 6, IsReserved = false });
        tables.Add(new Table { TableNo = 4, Capacity = 8, IsReserved = false });

        while (true)
        {
            Console.WriteLine("\n===== KAFE REZERVASIYA SISTEMI =====");
            Console.WriteLine("1. Bos masalari goster");
            Console.WriteLine("2. Masa rezervasiya et");
            Console.WriteLine("3. Rezervasiyalari goster");
            Console.WriteLine("4. Rezervasiyani sil");
            Console.WriteLine("5. Cixis");

            Console.Write("Secim daxil et: ");
            int secim = Convert.ToInt32(Console.ReadLine());

            if (secim == 1)
            {
                ShowTables();
            }
            else if (secim == 2)
            {
                AddReservation();
            }
            else if (secim == 3)
            {
                ShowReservations();
            }
            else if (secim == 4)
            {
                RemoveReservation();
            }
            else if (secim == 5)
            {
                break;
            }
            else
            {
                Console.WriteLine("Yanlis secim etdiniz.");
            }
        }
    }

    static void ShowTables()
    {
        Console.WriteLine("\nBos masalar:");

        foreach (var item in tables)
        {
            if (item.IsReserved == false)
            {
                Console.WriteLine("Masa No: " + item.TableNo +
                                  " | Tutum: " + item.Capacity);
            }
        }
    }

    static void AddReservation()
    {
        Console.Write("Musteri adi: ");
        string name = Console.ReadLine();

        Console.Write("Masa nomresi: ");
        int no = Convert.ToInt32(Console.ReadLine());

        bool tapildi = false;

        foreach (var item in tables)
        {
            if (item.TableNo == no)
            {
                tapildi = true;

                if (item.IsReserved == false)
                {
                    item.IsReserved = true;

                    Reservation r = new Reservation();
                    r.CustomerName = name;
                    r.TableNo = no;
                    r.Time = DateTime.Now.ToString();

                    reservations.Add(r);

                    Console.WriteLine("Rezervasiya ugurla edildi.");
                }
                else
                {
                    Console.WriteLine("Bu masa artiq doludur.");
                }
            }
        }

        if (tapildi == false)
        {
            Console.WriteLine("Bele masa yoxdur.");
        }
    }

    static void ShowReservations()
    {
        Console.WriteLine("\nRezervasiyalar:");

        foreach (var item in reservations)
        {
            Console.WriteLine(
                "Musteri: " + item.CustomerName +
                " | Masa: " + item.TableNo +
                " | Vaxt: " + item.Time
            );
        }
    }

    static void RemoveReservation()
    {
        Console.Write("Silmek istediyiniz masa nomresi: ");
        int no = Convert.ToInt32(Console.ReadLine());

        bool silindi = false;

        for (int i = 0; i < reservations.Count; i++)
        {
            if (reservations[i].TableNo == no)
            {
                reservations.RemoveAt(i);
                silindi = true;
                break;
            }
        }

        foreach (var item in tables)
        {
            if (item.TableNo == no)
            {
                item.IsReserved = false;
            }
        }

        if (silindi)
        {
            Console.WriteLine("Rezervasiya silindi.");
        }
        else
        {
            Console.WriteLine("Rezervasiya tapilmadi.");
        }
    }
}