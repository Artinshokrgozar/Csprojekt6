Console.Clear();
Console.Write("Shomare Mah: ");
var shomaremah=Convert.ToDouble(Console.ReadLine());
    if(shomaremah<1 || shomaremah>12)
    System.Console.WriteLine("Eror!");
    else if (shomaremah>=1 && shomaremah<=3)
    System.Console.WriteLine("Bahar");
    else if (shomaremah>=4 && shomaremah<=6)
    System.Console.WriteLine("Tabstan");
    else if (shomaremah>=7 && shomaremah>9 )
    System.Console.WriteLine("Paiez");
    else if (shomaremah>=10 && shomaremah<=12)
    System.Console.WriteLine("Zamestan");
