using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue three items with different priorities: "low" (1), "high" (5), "medium" (3).
    //           Dequeue once.
    // Expected Result: "high" is returned because it has the highest priority.
    // Defect(s) Found: 1) The loop upper bound was _queue.Count - 1, so the last item was never
    //                     considered when searching for the highest priority. If "high" happened to
    //                     be the last item it would be ignored and the wrong item returned.
    //                  2) _queue.RemoveAt was never called, so the item was never removed from the
    //                     queue. Subsequent calls always returned the same value and the queue never
    //                     shrank.
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("low", 1);
        priorityQueue.Enqueue("high", 5);
        priorityQueue.Enqueue("medium", 3);

        var result = priorityQueue.Dequeue();

        Assert.AreEqual("high", result);
    }

    [TestMethod]
    // Scenario: Enqueue two items with the same highest priority: "first" (5) then "second" (5),
    //           followed by "third" (2). Dequeue twice.
    // Expected Result: "first" is returned on the first Dequeue (FIFO for equal priority),
    //                  then "second" on the second Dequeue.
    // Defect(s) Found: The comparison used >= instead of >, causing a later item with the same
    //                  priority to replace the current winner. This violated FIFO ordering: "second"
    //                  would have been returned before "first".
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("first", 5);
        priorityQueue.Enqueue("second", 5);
        priorityQueue.Enqueue("third", 2);

        var firstResult = priorityQueue.Dequeue();
        var secondResult = priorityQueue.Dequeue();

        Assert.AreEqual("first", firstResult);
        Assert.AreEqual("second", secondResult);
    }

    // Add more test cases as needed below.

    [TestMethod]
    // Scenario: Call Dequeue on an empty PriorityQueue.
    // Expected Result: InvalidOperationException is thrown with the message "The queue is empty."
    // Defect(s) Found: No defect found. The empty-queue guard already throws the correct exception
    //                  type and message.
    public void TestPriorityQueue_EmptyQueue()
    {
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
        catch (AssertFailedException)
        {
            throw;
        }
        catch (Exception e)
        {
            Assert.Fail(
                string.Format("Unexpected exception of type {0} caught: {1}",
                               e.GetType(), e.Message)
            );
        }
    }

    [TestMethod]
    // Scenario: Enqueue two items: "only" (3) and "other" (1). Dequeue once and then verify
    //           the queue has exactly one item left.
    // Expected Result: "only" is returned and the queue length drops from 2 to 1.
    // Defect(s) Found: _queue.RemoveAt was missing, so the dequeued item stayed in the list.
    //                  The queue length would remain 2 instead of decreasing to 1.
    public void TestPriorityQueue_DequeueRemovesItem()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("only", 3);
        priorityQueue.Enqueue("other", 1);

        var result = priorityQueue.Dequeue();

        Assert.AreEqual("only", result);
        // After one dequeue the queue should contain exactly one item.
        // If RemoveAt was missing, Dequeue would return "only" again instead of "other".
        var second = priorityQueue.Dequeue();
        Assert.AreEqual("other", second);

        // Queue is now empty; next call must throw.
        Assert.ThrowsException<InvalidOperationException>(() => priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Enqueue "alpha" (1) then "omega" (9) so the highest-priority item is the last
    //           element in the internal list. Dequeue once.
    // Expected Result: "omega" is returned because it has the highest priority, even though it
    //                  is the last item in the queue.
    // Defect(s) Found: The loop ran while index < _queue.Count - 1, which excluded the last
    //                  element. When the highest-priority item was at the last position it was
    //                  never considered and the wrong item was returned.
    public void TestPriorityQueue_HighestPriorityAtLastPosition()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("alpha", 1);
        priorityQueue.Enqueue("omega", 9);

        var result = priorityQueue.Dequeue();

        Assert.AreEqual("omega", result);
    }
}
