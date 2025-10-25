namespace Domain;

public class Apartment
{
    public int Id { get; set; }
    public int Number { get; set; }
    public double Area { get; set; }
    public int FloorCount { get; set; }
    public int FlatCount { get; set; }
    public double Price { get; set; }

    public Apartment(int number,double area,int floorCount,int flatCount,double price)
    {
        Number = number;
        Area = area;
        FloorCount = floorCount;
        FlatCount = flatCount;
        Price = price;
    }

}
