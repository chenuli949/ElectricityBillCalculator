using ElectricityBillCalculator;
Console.WriteLine("###Electricity Bill Calculator###\n");
Console.WriteLine("Enter -99 to exit the application\n");


while (true)
{
    Console.Write("Enter the number of electricity units(kwh) consumed: ");
    var unitsConsumed = Console.ReadLine();
    bool isValid = decimal.TryParse(unitsConsumed, out decimal meterReading);

    if(meterReading == -99)
    {
        Console.WriteLine("Existing the program!");
        break;
    }
    else
    {
        ElectricityBill bill = new ElectricityBill(meterReading);
        bill.DisplayBill();
    }
        
}



