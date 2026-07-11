using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue different items of different priority numbers and dequeue them in decrement order.
    // Expected Result: Highest priority should be dequeued first
    // Defect(s) Found: Dequeue is happening in the same order as they were inserted
    public void TestPriorityQueue_1()
    {
        Console.WriteLine("========== TEST 1 ==========");
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("LowestPriority", 2);
        priorityQueue.Enqueue("HighestPriority", 6);
        priorityQueue.Enqueue("MediumPriority", 3);

        Assert.AreEqual("HighestPriority", priorityQueue.Dequeue());
        Assert.AreEqual("MediumPriority", priorityQueue.Dequeue());
        Assert.AreEqual("LowestPriority", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: If there's items with duplicated priorities, the first enqueued item should dequeue first
    // Expected Result: first enqueued item should dequeue first
    // Defect(s) Found: When using <= when comparing indexes in the dequeue function, keeps comparing causing to change priorities even if they are equal.
    public void TestPriorityQueue_2()
    {
        Console.WriteLine("========== TEST 2 ==========");
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("FirstEnquedItem", 2);
        priorityQueue.Enqueue("SecondEnquedItem", 2);

        Assert.AreEqual("FirstEnquedItem", priorityQueue.Dequeue());
        Assert.AreEqual("SecondEnquedItem", priorityQueue.Dequeue());    
    }


    [TestMethod]
    // Scenario: If the queue is empty, an error exception shall be thrown. This exception should be an InvalidOperationException with a message of "The queue is empty."
    // Expected Result: InvalidOperationException with a message of "The queue is empty."
    // Defect(s) Found: 
    public void TestPriorityQueue_3()
    {
        Console.WriteLine("========== TEST 3 ==========");
        var priorityQueue = new PriorityQueue();
        try
        {
        priorityQueue.Dequeue();
        Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
    }

    // Add more test cases as needed below.
}