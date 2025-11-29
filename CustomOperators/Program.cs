using CustomOperators; // THIS IS REQUIRED, BECAUSE THIS IS OUR OPERATOR NAMESPACE

// Original pipe operator example
Console.WriteLine("=== PIPE OPERATOR EXAMPLE ===");
var str = "18";

Console.WriteLine($"Before pipe operator: {str}; Type: {str.GetType()}");

var number = 
    str
    | int.Parse
    | (x => x * 2);

Console.WriteLine($"After pipe operator: {number}: Type: {number.GetType()}");

// New examples with enhanced operators
Console.WriteLine("\n=== COMPOSE OPERATOR EXAMPLES ===");

// Function composition examples
Func<string, int> parse = int.Parse;
Func<int, int> multiplyByTwo = x => x * 2;
Func<int, string> toString = x => $"Result: {x}";

// Forward composition: parse >> multiplyByTwo >> toString
var processNumber = parse >> multiplyByTwo >> toString;
Console.WriteLine($"Composed function result: {processNumber("25")}");

// Backward composition: toString << multiplyByTwo << parse
var processNumberBackward = toString << multiplyByTwo << parse;
Console.WriteLine($"Backward composed function result: {processNumberBackward("30")}");

Console.WriteLine("\n=== SAFE NAVIGATION OPERATOR EXAMPLES ===");

// Create sample data
var person = new Person 
{ 
    Name = "John Doe", 
    Age = 30,
    Address = new Address 
    { 
        Street = "123 Main St", 
        City = "New York", 
        Country = "USA" 
    },
    Hobbies = ["Reading", "Swimming", "Coding"]
};

var personWithoutAddress = new Person 
{ 
    Name = "Jane Smith", 
    Age = 25,
    Address = null,
    Hobbies = new List<string>()
};

// Safe navigation examples
var city = person % (p => p.Address?.City);
Console.WriteLine($"Person's city: {city}");

// Safe collection access
var firstHobby = person.Hobbies % 0;
Console.WriteLine($"First hobby: {firstHobby}");

var thirdHobby = person.Hobbies % 2;
Console.WriteLine($"Third hobby: {thirdHobby}");

var missingHobby = person.Hobbies % 10;
Console.WriteLine($"Missing hobby (index 10): {missingHobby ?? "Not found"}");

Console.WriteLine("\n=== MAYBE OPERATOR EXAMPLES ===");

string? nullableString = null;
string? nonNullString = "Hello World";

// Maybe with fallback value
var result1 = nullableString & "Default Value";
Console.WriteLine($"Nullable string with fallback: {result1}");

var result2 = nonNullString & "Default Value";
Console.WriteLine($"Non-null string with fallback: {result2}");

Console.WriteLine("\n=== APPLY OPERATOR EXAMPLES ===");

Func<int, int> square = x => x * x;
Func<string, int> stringLength = s => s.Length;

// Apply operator examples
var squaredValue = square ^ 5;
Console.WriteLine($"Square of 5: {squaredValue}");

var lengthValue = stringLength ^ "Hello World";
Console.WriteLine($"Length of 'Hello World': {lengthValue}");

Console.WriteLine("\n=== REAL-WORLD SCENARIO EXAMPLE ===");

// Real-world scenario: Processing employee data
var company = new Company
{
    Name = "Tech Corp",
    Employees =
    [
        new() { 
            Id = 1, 
            Person = new Person 
            { 
                Name = "Alice Johnson", 
                Age = 35,
                Address = new Address { City = "San Francisco", Country = "USA" }
            },
            Salary = 75000,
            HireDate = new DateTime(2020, 3, 15)
        },
        new() { 
            Id = 2, 
            Person = new Person 
            { 
                Name = "Bob Smith", 
                Age = 28,
                Address = null // No address
            },
            Salary = 65000,
            HireDate = new DateTime(2022, 7, 10)
        },
        new() { 
            Id = 3, 
            Person = new Person 
            { 
                Name = "Carol Williams", 
                Age = 42,
                Address = new Address { City = "London", Country = "UK" }
            },
            Salary = 85000,
            HireDate = new DateTime(2018, 11, 5)
        }
    ]
};

// Get employee names from UK using safe navigation
var ukEmployees = company.Employees
    .Where(e => (e.Person % (p => p.Address?.Country)) == "UK")
    .Select(e => e.Person.Name)
    .ToList();

Console.WriteLine($"UK Employees: {string.Join(", ", ukEmployees)}");

// Calculate average salary of employees with addresses using pipe and safe navigation
var employeesWithAddresses = company.Employees
    .Where(e => (e.Person % (p => p.Address)) != null)
    .ToList();

var averageSalary = employeesWithAddresses
    .Select(e => e.Salary)
    .ToList()
    | (salaries => salaries.Count > 0 ? salaries.Average() : 0);

Console.WriteLine($"Average salary of employees with addresses: ${averageSalary:F2}");

// Process employee data with function composition
Func<decimal, decimal> calculateBonus = salary => salary * 0.1m;
Func<decimal, string> formatCurrency = amount => $"${amount:F2}";

var bonusProcessing = calculateBonus >> formatCurrency;

var employeeBonus = bonusProcessing ^ 75000m;
Console.WriteLine($"Bonus for $75,000 salary: {employeeBonus}");
