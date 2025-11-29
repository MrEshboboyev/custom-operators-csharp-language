namespace CustomOperators;

public class Person
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public Address? Address { get; set; }
    public List<string> Hobbies { get; set; } = new();
}

public class Address
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}

public class Employee
{
    public int Id { get; set; }
    public Person Person { get; set; } = new();
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
}

public class Company
{
    public string Name { get; set; } = string.Empty;
    public List<Employee> Employees { get; set; } = new();
}