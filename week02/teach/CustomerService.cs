/// <summary>
/// Maintain a Customer Service Queue.  Allows new customers to be 
/// added and allows customers to be serviced.
/// </summary>
public class CustomerService {
    public static void Run() {
        // Example code to see what's in the customer service queue:
        // var cs = new CustomerService(10);
        // Console.WriteLine(cs);

        // Test Cases

        // Test 1
        // Scenario: Trying to serve a customer when the queue is empty
        // Expected Result: An error message should be displayed
        Console.WriteLine("Test 1");
        var testService = new CustomerService(5);
        testService.ServeCustomer();
        // Defect(s) Found: the program crashes and no messages are shown, as it tries to remove the customer first, needs to check the queue first

        Console.WriteLine("=================");

        // Test 2
        // Scenario: Create a Queue with and inmvalid capacity number
        // Expected Result: The queue shoul be then created with a defaul size of 10
        Console.WriteLine("Test 2");
        testService = new CustomerService(0);
        Console.WriteLine(testService);

        // Defect(s) Found: All good!

        Console.WriteLine("=================");

        // Test 3
        // Scenario: Add a new customer into the queue
        // Expected Result: The queue is shown with the new customer in it
        Console.WriteLine("Test 3");
        testService = new CustomerService(5);
        Console.WriteLine(testService);
        testService.AddNewCustomer();
        Console.WriteLine(testService);

        // Defect(s) Found: All good!

        Console.WriteLine("=================");

        // Test 4
        // Scenario: Add a new customer into the queue, WHEN THIS ONE IS FULL
        // Expected Result: An error message should be displayed
        Console.WriteLine("Test 4");
        testService = new CustomerService(1);
        testService.AddNewCustomer();
        testService.AddNewCustomer();

        // Defect(s) Found: All good!

        Console.WriteLine("=================");

        // Test 5
        // Scenario: Serve a Customer should dequeue the customer and display the details
        // Expected Result: An error message should be displayed
        Console.WriteLine("Test 5");
        testService = new CustomerService(3);
        Console.WriteLine(testService);
        testService.AddNewCustomer();
        Console.WriteLine(testService);
        testService.ServeCustomer();
        Console.WriteLine(testService);

        // Defect(s) Found: Customer was removed before their details were stored or displayed

        Console.WriteLine("=================");

        // Add more Test Cases As Needed Below
    }

    private readonly List<Customer> _queue = new();
    private readonly int _maxSize;

    public CustomerService(int maxSize) {
        if (maxSize <= 0)
            _maxSize = 10;
        else
            _maxSize = maxSize;
    }

    /// <summary>
    /// Defines a Customer record for the service queue.
    /// This is an inner class.  Its real name is CustomerService.Customer
    /// </summary>
    private class Customer {
        public Customer(string name, string accountId, string problem) {
            Name = name;
            AccountId = accountId;
            Problem = problem;
        }

        private string Name { get; }
        private string AccountId { get; }
        private string Problem { get; }

        public override string ToString() {
            return $"{Name} ({AccountId})  : {Problem}";
        }
    }

    /// <summary>
    /// Prompt the user for the customer and problem information.  Put the 
    /// new record into the queue.
    /// </summary>
    private void AddNewCustomer() {
        // Verify there is room in the service queue
        if (_queue.Count >= _maxSize) {
            Console.WriteLine("Maximum Number of Customers in Queue.");
            return;
        }

        Console.Write("Customer Name: ");
        var name = Console.ReadLine()!.Trim();
        Console.Write("Account Id: ");
        var accountId = Console.ReadLine()!.Trim();
        Console.Write("Problem: ");
        var problem = Console.ReadLine()!.Trim();

        // Create the customer object and add it to the queue
        var customer = new Customer(name, accountId, problem);
        _queue.Add(customer);
    }

    /// <summary>
    /// Dequeue the next customer and display the information.
    /// </summary>
    private void ServeCustomer() {
        if (_queue.Count == 0)
        {
            Console.WriteLine("There are no customers in the queue");
        } 
        else
        {
            var customer = _queue[0];
            _queue.RemoveAt(0);
            Console.WriteLine(customer);
        }
    }

    /// <summary>
    /// Support the WriteLine function to provide a string representation of the
    /// customer service queue object. This is useful for debugging. If you have a 
    /// CustomerService object called cs, then you run Console.WriteLine(cs) to
    /// see the contents.
    /// </summary>
    /// <returns>A string representation of the queue</returns>
    public override string ToString() {
        return $"[size={_queue.Count} max_size={_maxSize} => " + string.Join(", ", _queue) + "]";
    }
}