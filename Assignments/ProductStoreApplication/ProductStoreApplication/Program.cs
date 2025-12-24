using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using static System.Console;

public class Product
{
    //static arrays that holds the codes and the category names
    public static string[] categoryCodes = { "a", "b", "f", "t", "o" };
    public static string[] categoryNames = { "Apparel", "Books", "Foods", "Toys", "Others" };

    //Data fields for Product 
    private string productID;
    private string productCategoryName;

    public string ProductID
    {
        get { return productID; }
        set
        {
            productID = value; // Sets the value from the string recieved
            productCategoryName = categoryNames[CheckIndexPostion(value)]; // Gets the index position to classify which category does the ID belong to. 
        }
    }

    // Properties to hold ProductName, ProductQuantity and ProductPrice
    public string ProductName { get; set; }
    public int ProductQuantity { get; set; }
    public double ProductPrice { get; set; }

    //Empty constructor 
    public Product()
    {
    }

    //Constructor with all 4 data fields
    public Product(string id, string name, int quantity, double price)
    {
        ProductID = id;
        ProductName = name;
        ProductQuantity = quantity;
        ProductPrice = price;
    }

    // ToString method to display all the properties
    public override string ToString()
    {
        return $"\t{ProductID}\t\t{ProductName}\t\t\t\t{productCategoryName} \t\t${ProductPrice}\t\t\t{ProductQuantity}";
    }

    //Method that returns the index of the of the type of category 
    private int CheckIndexPostion(string id)
    {
        const int othersPostion = 4; //
        for (int i = 0; i < categoryCodes.Length; i++)
        {
            // if the code exits in the category codes then returns the corresponding category name
            if (categoryCodes[i].StartsWith(id[0]))
            {
                return i;
            }
        }
        //if not then by default it would return others position for example c-11 is categorised to o-11 hence others category.
        return othersPostion;
    }
}


public class Program
{
    public static void Main(string[] args)
    {
        DisplayIntroduction();
        int numProducts = InputValue(1, 30);
        Product[] products = new Product[numProducts];
        GetProductData(products);
        DisplayAllProducts(products);
        GetProductLists(products);
    }

    //Method that displays the introduction of the Program
    public static void DisplayIntroduction()
    {
        WriteLine(" ******************************************************************");
        WriteLine("****************** ProductStore Application ************************");
        WriteLine("-------------------------------------------------------------------");
        WriteLine("*********************** KANISHQ CHANDRAPRAKASH *********************");
        WriteLine(" ********************** N11766239 *********************************");
        WriteLine();
    }

    //Method to get the number of Products
    public static int InputValue(int min, int max)
    {
        int numProducts;
        while (true)
        {
            Write("Please enter an integer which is in the range of (1-30)>>");
            if (int.TryParse(ReadLine(), out numProducts) && numProducts >= min && numProducts <= max)
            {
                WriteLine("***********************************************************");
                return numProducts;
            }

            Write("Invalid input. Please enter a valid number between 1 and 30.");
        }
    }

    //Method that gets the input value in particular format that we want to get it. 
    public static bool CheckString(string id)
    {
        const int maxLength = 4;
        if (id.Length != maxLength)
            return false;
        if (char.IsLower(id[0]) && id[1] == '-' && char.IsDigit(id[2]) && char.IsDigit(id[3]))
            return true;
        return false;
    }

    private static void GetProductData(Product[] products)
    {
        for (int i = 0; i < products.Length; i++)
        {
            products[i] = new Product();// Creates objects everytime a new Product values are entered
            Write("\nEnter Product name>>");
            products[i].ProductName = ReadLine();

            WriteLine("Product category codes are :");
            for (int j = 0; j < Product.categoryCodes.Length; j++)
            {
                WriteLine($"\t{Product.categoryCodes[j]}- \t{Product.categoryNames[j]}");
            }

            while (true)
            {
                Write("Enter product id which starts with a category code and ends a with 2 -digit number >>");
                string id = ReadLine();
                if (CheckString(id)) // Checks if the string enterd is in correct format
                {
                    // checks if the first letter entered exits in category codes
                    if (Product.categoryCodes.Contains(id[0].ToString()))
                    {
                        products[i].ProductID = id;
                        break;
                    }
                    //if not changes that first letter to o and saves it in the Product object 
                    else
                    {
                        products[i].ProductID = "o" + id.Substring(1);//for others
                        break;
                    }
                }
                WriteLine("Invalid product ID. Please enter a valid format (e.g., 'a-11').");
            }
            Write("Enter Product price: ");
            products[i].ProductPrice = double.Parse(ReadLine());
            Write("Enter Product quantity>> ");
            products[i].ProductQuantity = int.Parse(ReadLine());
        }
    }

    //Displays all the products in the Store
    public static void DisplayAllProducts(Product[] products)
    {
        WriteLine("*********************************************************************************");
        WriteLine("\n Information of all products:");
        Console.WriteLine("\tProduct ID\tProduct Name\t\tProduct Category\tProduct Price\tProduct Quantity");
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }
    }

    //Gets the products list from the entered code. 
    private static void GetProductLists(Product[] products)
    {
        WriteLine("*********************************************************************************");
        WriteLine("\n Enter a product category code to see the list of product in the category");
        for (int j = 0; j < Product.categoryCodes.Length; j++)
        {
            WriteLine($"\t{Product.categoryCodes[j]}- \t{Product.categoryNames[j]}");
        }

        while (true)
        {
            WriteLine("Enter an category code or Z to quit>> ");
            string code = ReadLine();
            bool found = false; // Sets by default to false
            if (code.ToUpper() == "Z")
                break; // If the category code is z or Z end the application
            for (int i = 0; i < products.Length; i++)
            {
                // If the product code is found then display the information and turn the flag to true
                if (products[i].ProductID.StartsWith(code))
                {
                    WriteLine(products[i].ToString());
                    found = true;
                }
            }
            // If the entered code is valid but there are no Products then display this message
            if (Product.categoryCodes.Contains(code[0].ToString()) && found != true)
            {
                WriteLine("No Products in this category", code);
                found = true;

            }

            // Entered code is not valid
            if (!found)
            {
                WriteLine("{0} is not a valid category code", code);
            }
        }
    }
}