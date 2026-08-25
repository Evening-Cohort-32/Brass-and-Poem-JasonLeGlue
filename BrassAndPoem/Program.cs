//create a "products" variable here to include at least five Product instances. Give them appropriate ProductTypeIds.
using BrassAndPoem.Models;

List<Product> products = new List<Product>();
products.Add(new Product(
    "Chapbook",
    9.99m,
    1
));
products.Add(new Product(
    "Poetry Book",
    19.99m,
    1
));
products.Add(new Product(
    "Trombone",
    199.99m,
    2

));
products.Add(new Product(
    "Trumpet",
    249.99m,
    2
));
products.Add(new Product(
    "French Horn",
    299.99m,
    2
));

//create a "productTypes" variable here with a List of ProductTypes, and add "Brass" and "Poem" types to the List. 
List<ProductType> productTypes = new List<ProductType>();
productTypes.Add(new ProductType(
    "Poem",
    1
));
productTypes.Add(new ProductType(
    "Brass",
    2
));

//put your greeting here
Console.WriteLine("Welcome to the Brass and Poem Shop!");

//implement your loop here
bool running = true;
while (running)
{
    DisplayMenu();
    string input = Console.ReadLine();
    int.TryParse(input, out int choice);

    switch (choice)
    {
        case 1:
            DisplayAllProducts(products, productTypes);
            break;
        case 2:
            DeleteProduct(products, productTypes);
            break;
        case 3:
            AddProduct(products, productTypes);
            break;
        case 4:
            UpdateProduct(products, productTypes);
            break;
        case 5: //End program
            running = false;
            break;
    }


}

void DisplayMenu()
{
    Console.WriteLine(@"Choose an option:
    1. Display all products
    2. Delete a product
    3. Add a new product
    4. Update product properties
    5. Exit");
    Console.WriteLine();
}

void DisplayAllProducts(List<Product> products, List<ProductType> productTypes)
{
    int index = 1;
    foreach (Product item in products)
    {
        Console.WriteLine($"{index}. {item.Name}: ${item.Price} ({productTypes.FirstOrDefault(p => p.Id == item.ProductTypeId).Title})");
        index = index + 1;
    }
}

void DeleteProduct(List<Product> products, List<ProductType> productTypes)
{
    Console.WriteLine("Which item would you like to delete?");
    DisplayAllProducts(products, productTypes);

    string input = Console.ReadLine();
    int.TryParse(input, out int choice);

    //Making choice zero index
    int indexedChoice = choice - 1;

    products.RemoveAt(indexedChoice);


}

void AddProduct(List<Product> products, List<ProductType> productTypes)
{
    Console.WriteLine("Enter the product name:");
    string name = Console.ReadLine();

    Console.WriteLine("Enter the product price:");
    string priceInput = Console.ReadLine();
    decimal price = Convert.ToDecimal(priceInput);

    Console.WriteLine(@"Which category is the item in:
    Type 1 for Poem.
    Type 2 for Brass.");
    string productTypeIdInput = Console.ReadLine();
    int.TryParse(productTypeIdInput, out int productTypeId);

    products.Add(new Product(
        name,
        price,
        productTypeId
    ));


}

void UpdateProduct(List<Product> products, List<ProductType> productTypes)
{
    DisplayAllProducts(products, productTypes);
    Console.WriteLine(@"
    Which item number would you like to update?");
    string input = Console.ReadLine();
    int.TryParse(input, out int itemChoice);
    //Making item choice match with zero indexed List
    itemChoice = itemChoice - 1;

    Console.WriteLine(@"Enter an updated name.
    (Leave empty if you do not wish to change name.)");
    string name = Console.ReadLine();

    if (name != "")
    {
        products[itemChoice].Name = name;
    }

    Console.WriteLine(@"Enter an updated price.
    (Leave empty if you do not wish to change price.)");
    string priceInput = Console.ReadLine();
    if (priceInput != "")
    {
        decimal price = Convert.ToDecimal(priceInput);
        products[itemChoice].Price = price;
    }


    Console.WriteLine(@"Enter an updated category.
    1 for Poem
    2 for Brass
    (Leave empty if you do not wish to change product type.)");
    string typeInput = Console.ReadLine();
    if (typeInput != "")
    {
        int type = int.Parse(typeInput);
        products[itemChoice].ProductTypeId = type;

    }





}

// don't move or change this!
public partial class Program { }