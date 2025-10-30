using System.Drawing;

namespace Restoran;
public class Restoran1
{
    public string Name { get; set; }
    public string Address { get; set; }
    public Dish[] Menu { get; set; }
    public Order[] Orders { get; set; }
    public Restoran1(string name)
    {
        Name = name;      
        Menu= new Dish[0];
        Orders= new Order[0];
    }
    public void AddDish(Dish dish)
    {
        Dish[] newMenu=new Dish[Menu.Length+1];
        for(int i = 0; i < Menu.Length; i++)
        {
            newMenu[i] = Menu[i];
        }
        newMenu[Menu.Length] = dish;
        Menu = newMenu;
    }
    public void PlaceOrder(Order order)
    {
        Order[] newOrders = new Order[Menu.Length+1];
        for(int i=0; i < Menu.Length; i++)
        {
            newOrders[i]=Orders[i];
        }
        newOrders[Menu.Length] = order;
        Orders = newOrders;
    }
    public Order GetOrderById( int id)
    {
        foreach(var o in Orders)
        {
            if(o.Id == id) return o;
        }
            return null;
    }
}
public class Dish
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get;}
    public Category Category { get; set; }
    public Dish(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
    public void FindDishByCategory(Dish[] dishes,Category category)
    {

    }
}
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Dish[] Dishes { get; set; }
    public Category(int id,string name)
    {
        Id = id;
        Name = name;
        
    }
}
public class Order
{
    public int Id { get; set; }
    public Dish[] Dishes { get; set; }
    public double TotalAmount 
    {
        get
        {
            double total = 0;
            foreach(var d in Dishes)
            {
                total += d.Price;
            }
                return total;
        }
    }
    public Order(int id)
    {
        Id=id;
    }

}


