using System;

public class Node
{
    public int Data;
    public Node Next;
    public Node(int data)
    {
        Data = data;
        Next = null;
    }
}

public class Queue
{
    private Node front;
    private Node rear;

    public Queue()
    {
        front = null;
        rear = null;
    }
    public void Insert(int data)
    {
        Node newNode = new Node(data);

        if (rear == null)
        {
            front = rear = newNode;
        }
        else
        {
            rear.Next = newNode;
            rear = newNode;
        }
        Console.WriteLine($"{data} inserted into queue.");
    }

    public void Delete()
    {
        if (front == null)
        {
            Console.WriteLine("Queue is empty. Nothing to delete.");
            return;
        }

        Console.WriteLine($"{front.Data} deleted from queue.");
        front = front.Next;

        if (front == null) // Queue became empty
        {
            rear = null;
        }
    }
    public void Display()
    {
        if (front == null)
        {
            Console.WriteLine("Queue is empty.");
            return;
        }

        Node temp = front;
        Console.Write("Queue: ");
        while (temp != null)
        {
            Console.Write(temp.Data + " ");
            temp = temp.Next;
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Queue q = new Queue();
        int choice;

        do
        {
            Console.WriteLine("\nQueue Operations:");
            Console.WriteLine("1. Insert");
            Console.WriteLine("2. Delete");
            Console.WriteLine("3. Display");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter value to insert: ");
                    if (int.TryParse(Console.ReadLine(), out int value))
                    {
                        q.Insert(value);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter an integer.");
                    }
                    break;

                case 2:
                    q.Delete();
                    break;

                case 3:
                    q.Display();
                    break;

                case 4:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Please select between 1-4.");
                    break;
            }

        } while (choice != 4);
    }
}
