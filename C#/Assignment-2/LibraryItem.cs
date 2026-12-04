using System;

namespace LibraryManagementSystem
{
    
    public abstract class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }

        
        public abstract double CalculateLateFee(int daysOverdue);

      
        public void ShowCategory()
        {
            Console.WriteLine("Category: General Library Item");
        }
    }

    
    public partial class PhysicalBook : LibraryItem
    {
        public string ShelfLocation { get; set; }
    }

   
    public partial class PhysicalBook
    {
        
        public override double CalculateLateFee(int daysOverdue)
        {
            return daysOverdue * 1.50; 
        }

        
        public new void ShowCategory()
        {
            Console.WriteLine($"Category: Physical Book (Shelf: {ShelfLocation})");
        }
    }

    public class EBook : LibraryItem
    {
        public double FileSizeMB { get; set; }

       
        public override double CalculateLateFee(int daysOverdue)
        {
            return 0.0; 
    }

    class Program
    {
        static void Main()
        {
            PhysicalBook book1 = new PhysicalBook
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                ShelfLocation = "A3-12"
            };

            EBook ebook1 = new EBook
            {
                Title = "C# in Depth",
                Author = "Jon Skeet",
                FileSizeMB = 14.5
            };

            
            book1.ShowCategory(); 
            LibraryItem itemRef = book1;
            itemRef.ShowCategory(); 

            
            Console.WriteLine($"'{book1.Title}' Late Fee (4 days): ${book1.CalculateLateFee(4)}");
            Console.WriteLine($"'{ebook1.Title}' Late Fee (4 days): ${ebook1.CalculateLateFee(4)}");
        }
    }
}
}
