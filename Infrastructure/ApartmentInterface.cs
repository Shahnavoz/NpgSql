using Domain;

public interface IApartment
{
    public void AddApartment(Apartment apartment);

    public void ShowAllApartments();
    public void ShowApartmentsByArea(int num);
    public void UpdateApartmentsByPrice(double price,int aId);
    public void DeleteApartmentsByNumber(int number);
}