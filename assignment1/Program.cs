//assignment1:purchase discount
Console.WriteLine("Please enter your bill amount");
double bill = Convert.ToDouble(Console.ReadLine());
if (bill >= 500)

{
    double billAfter = bill-(bill * 0.20 );
    Console.WriteLine($"20% discount applied , the total amount after discount = {billAfter}");
} else if ( bill>=300 && bill <= 499) {
    double billAfter = bill - (bill * 0.10 );
    Console.WriteLine($"10% discount applied , the total amount after discount = {billAfter}");

}else
{
    Console.WriteLine($" No discount applied ,your bill amount = {bill}");
}
