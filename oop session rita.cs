//question 1 a) the original value remains unchanged beacause struct is value type
// question 1 b)both variables see the change because they have the same object
//question 2 a) all fields are public so anyone can access
// internal data isn't protected
// no validation for deliveryfee

//question 2 b) make fields private to protect them
// use public properties to control

#region q1
public struct DeliveryAdress
{
    public string city;
    public string street;
    public int BuildingNumber;
    public DeliveryAdress(string city, string street, int BuildingNumber)
    {
        city = city;
        street = street;
        BuildingNumber = BuildingNumber;
    }
    public string GetFullAdress()
    {
        return BuildingNumber + "" + street + "," + city;
    }

}
#endregion

#region q2
public class shipment
{
    private string _description;
    private double _weight;
    private decimal _deliveryfee;

    public string TrackingCode { get; private set; }
    public string Description
    {
        get
        {
            return _description;
        }
        set
        {
            if (!string.IsNullOrEmpty(value))
                _description = value;
        }
    }
    public double weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }
    public decimal Deliveryfee
    {
        get { return _deliveryfee; }
        private set
        {
            if (value > 0)
                _deliveryfee = value;
        }
    }
    public DeliveryAdress Destination { get; set; }
    public decimal Estimatedcost
    {
        get { return Deliveryfee + ((decimal)weight * 5); }
    }
    // first constructor
    public void Shipment(string trackingcode)
    {
        TrackingCode = string.IsNullOrWhiteSpace(TrackingCode) ? "UNKNOWN" : trackingcode;
        _description = "unknown";
        _weight = 1;
        _deliveryfee = 50;
        Destination = new DeliveryAdress("unknown", "unknown", 0);
    }
    //second constructor
    public shipment(
   string trackingcode,
   string description,
   double weight,
   decimal deliveryfee,
   DeliveryAdress destination
)
    {
        description = description;
        weight = weight;
        deliveryfee = deliveryfee;
        destination = destination;

    }
    public void updateDeliveryfee(decimal newfee)
    {
        if (newfee > 0)
            Deliveryfee = newfee;

    }
    public void printshipment()
    {
        Console.WriteLine("trackingcode:" + TrackingCode);
        Console.WriteLine("Description:" + Description);
        Console.WriteLine("weight:" + weight + "kg");
        Console.WriteLine("Deliveryfee" + Deliveryfee + "egp");
        Console.WriteLine("Destination" + Destination.GetFullAdress());
        Console.WriteLine("estimated code:" + Estimatedcost + "egp");

    }
    #endregion
    #region q3
    public class Deliverycenter
    {
        private shipment[] shipments = new shipment[10];
        public shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];
                return null;

            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;

            }
        }
        public shipment this[string trackingcode]
        {
            get
            {

                foreach (shipment shipment in shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingcode)
                    {
                        return shipment;
                    }
                }
                return null;
            }

        }
        public bool AddShipment(shipment shipment)
        {
            if (shipment == null)
                return false;
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }

            }
            return false;

        }
    }
    #endregion

    #region q4
    class program
    {
        private string street;

        public void main(string[] args)
        {
            Deliverycenter center = new Deliverycenter();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("\nenter shipment" + (i + 1) + "Data");
                Console.WriteLine("TrackingCode:");
                string code = Console.ReadLine();

                Console.WriteLine("Description:");
                string description = Console.ReadLine();

                Console.WriteLine("weight:");
                double weight = double.Parse(Console.ReadLine());

                Console.WriteLine("Deliveryfee:");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.WriteLine("city:");
                string city = Console.ReadLine();

                Console.WriteLine("street:");
                int building = int.Parse(Console.ReadLine());

                Console.WriteLine("Building Number;");
                int Building = int.Parse(Console.ReadLine());
                DeliveryAdress adress =
                    new DeliveryAdress(city, street, building);
                shipment shipment = new shipment(
                    code,
                    description,
                    weight,
                    fee,
                    adress
                    );
                if (center.AddShipment(shipment))
                    Console.WriteLine("shipment added successfully.");
                else
                    Console.WriteLine("Delivery center is full.");

            }
            Console.WriteLine("\n---all shipments ---");
            for (int i = 0; i < 3; i++)
            {
                shipment shipment = center[i];
                if (shipment != null)
                {
                    shipment.printshipment();
                    Console.WriteLine();
                }

            }
            Console.WriteLine("Enter tracking code to search");
            string searchCode = Console.ReadLine();
            shipment foundShipment = center[searchCode];
            if (foundShipment != null)
            {
                Console.WriteLine("\nshipment found:");
                foundShipment.printshipment();

            }
            else
            {
                Console.WriteLine("shipment not found.");

            }

            Console.WriteLine("\n---struct copy test ---");
            DeliveryAdress originalAdress =
                new DeliveryAdress("cairo", "Tahrir street", 15);
            DeliveryAdress copieAdress = originalAdress;
            copieAdress.BuildingNumber = 30;
            copieAdress.street = "ibrahimia";
            Console.WriteLine("original Adress:" + originalAdress.GetFullAdress());
            Console.WriteLine("copied Adress" + copieAdress.GetFullAdress());


        }
    }
}
#endregion

