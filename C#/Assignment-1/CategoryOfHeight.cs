class CategoryOfHeight
{
    static void Main( String[] args)
    {
        Console.Write("Enter the the Height in Inches : ");
        double inch=Convert.ToDouble(Console.ReadLine());

        double inchToCM=inch*2.54;
        if(inchToCM >= 178)
        {
            Console.Write("the is above equal to 178 CM : "+inchToCM);
        }
        else
        {
            Console.Write("the is below to 178 CM : "+inchToCM);
        }
    }
}