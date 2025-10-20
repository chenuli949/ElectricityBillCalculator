namespace ElectricityBillCalculator;

public class ElectricityBill
{
    public decimal unitsConsumed;
    public decimal fixedCharge;
    public decimal importCharge;
    public decimal totalAmount;

    public decimal FixedCharge {  get; private set; }
    public decimal ImportCharge { get; private set; }

    public ElectricityBill(decimal units)
    {
        unitsConsumed = units;
    }

    public decimal CalculateUnitCharge(decimal unitsConsumed)
    {
        //Consumption 0-60kwh per month
        if (unitsConsumed <= 60)
        {
            if (unitsConsumed >= 0 && unitsConsumed <= 30)
            {
                importCharge = unitsConsumed * 4.50M;

            }
            else if (unitsConsumed <= 60)
            {
                decimal firstBlock = 30;
                decimal secondBlock = unitsConsumed - firstBlock;

                importCharge = (firstBlock * 4.50M) + (secondBlock * 8.00M);
            }

        }
        //Consumption above 60kwh per month
        else {
            decimal firstBlock = 60;
            decimal remaining = unitsConsumed - firstBlock;
            importCharge = firstBlock * 12.75M;

            //Block 2 : 61-90 (max 30)
            if(remaining > 0)
            {
                decimal secondBlock = (remaining > 30) ? 30 : remaining;
                importCharge += secondBlock * 18.50M;
                remaining -= secondBlock;
            }

            //Block 3 : 91-120 (max 30)
            if (remaining > 0) {
                decimal thirdBlock = (remaining > 30) ? 30: remaining;
                importCharge += thirdBlock * 24.00M;
                remaining -= thirdBlock;
            }

            //Block 4 : 121-180 (max 60)
            if (remaining > 0)
            {
                decimal fourthBlock = (remaining > 60) ? 60 : remaining;
                importCharge += fourthBlock * 41.00M;
                remaining -= fourthBlock;
            }

            ////Block 5 : Above 180
            if (remaining > 0)
            {
                importCharge += remaining * 61.00M;
            }

        }

        return importCharge;
    }


    //Calculate fixed charge and total charge
    public decimal CalculateFixed(decimal unitsConsumed)
    {
        if (unitsConsumed <= 60)
        {
            FixedCharge = (unitsConsumed <= 30) ? 80.00M : 210.00M;
        }
        else if (unitsConsumed <= 90)
        {
            FixedCharge = 400.00M;
        }
        else if (unitsConsumed <= 120)
        {
            FixedCharge = 1000.00M;
        }
        else if (unitsConsumed <= 180)
        {
            FixedCharge = 1500.00M;
        }
        else
        {
            FixedCharge = 2100.00M;
        }
        //ImportCharge =CalculateUnitCharge(unitsConsumed);
        return FixedCharge;
    }


    public void DisplayBill()
    {
        Console.WriteLine("\n####### Electricity Bill #######\n");
        Console.WriteLine($"Units Consumed: \t{unitsConsumed}");
        DisplayImportCharge();
        ImportCharge = CalculateUnitCharge(unitsConsumed);
        Console.WriteLine($"Import Charge/LKR: \t{ImportCharge}");
        FixedCharge = CalculateFixed(unitsConsumed);
        Console.WriteLine($"Fixed Charge/LKR: \t{FixedCharge}");
        totalAmount = ImportCharge + FixedCharge;
        Console.WriteLine($"\nTotal Charge/LKR: \t{totalAmount}");
        Console.WriteLine("\n###############################");

    }


    public void DisplayImportCharge()
    {
        decimal remaining;
        Console.WriteLine("\nImport Charge Breakdown:");

        if (unitsConsumed <= 60)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Below 60 units");
            Console.ResetColor();

            Console.ForegroundColor= ConsoleColor.DarkYellow;
            decimal firstBlock = (unitsConsumed < 30) ? unitsConsumed: 30;
            decimal blockCharge = firstBlock * 4.5M;
            importCharge += blockCharge;

            Console.WriteLine($"4.50 x {firstBlock} = {blockCharge}");
            remaining = unitsConsumed - firstBlock;

            if(remaining > 0)
            {
                decimal secondBlock = remaining;
                blockCharge = secondBlock * 8.0M;
                importCharge += blockCharge;
                Console.WriteLine($"8.00 x {secondBlock} = {blockCharge}");
            }
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Above 60 units");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            int firstBlock = 60;
            remaining = unitsConsumed - firstBlock;
            decimal blockCharge = firstBlock * 12.75M;
            importCharge += blockCharge;

            Console.WriteLine($"12.75 x {firstBlock} = {blockCharge}");

            //Block 2 : 61-90 (max 30)
            if (remaining > 0)
            {
                decimal secondBlock = (remaining > 30) ? 30 : remaining;
                blockCharge = secondBlock * 18.50M;
                importCharge += blockCharge;
                remaining -= secondBlock;
                Console.WriteLine($"18.50 x {secondBlock} = {blockCharge}");
            }

            //Block 3 : 91-120 (max 30)
            if (remaining > 0)
            {
                decimal thirdBlock = (remaining > 30) ? 30 : remaining;
                blockCharge = thirdBlock * 24.00M;
                importCharge += blockCharge;
                remaining -= thirdBlock;
                Console.WriteLine($"24.00 x {thirdBlock} = {blockCharge}");
            }

            //Block 4 : 121-180 (max 60)
            if (remaining > 0)
            {
                decimal fourthBlock = (remaining > 60) ? 60 : remaining;
                blockCharge = fourthBlock * 41.00M;
                importCharge += blockCharge;
                remaining -= fourthBlock;
                Console.WriteLine($"41.00 x {fourthBlock} = {blockCharge}");
            }

            ////Block 5 : Above 180
            if (remaining > 0)
            {
                blockCharge = remaining * 61.00M;
                importCharge += blockCharge;
                Console.WriteLine($"61.00 x {remaining} = {blockCharge}");
            }

            Console.ResetColor();
        }
    }
}
