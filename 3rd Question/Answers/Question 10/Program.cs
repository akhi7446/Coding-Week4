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

public class Stack
{
    private Node top;

    public Stack()
    {
        top = null;
    }

    public void Push(int data)
    {
        Node newNode = new Node(data);
        newNode.Next = top;
        top = newNode;
        Console.WriteLine($"{data} pushed onto stack.");
    }

    public void Pop()
    {
        if (top == null)
        {
            Console.WriteLine("Stack is empty. Nothing to pop.");
            return;
        }

        Console.WriteLine($"{top.Data} popped from stack.");
        top = top.Next;
    }

    public void Display()
    {
        if (top == null)
        {
            Console.WriteLine("Stack is empty.");
            return;
        }

        Node temp = top;
        Console.Write("Stack (top to bottom): ");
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
        Stack stack = new Stack();

        while (true)
        {
            Console.WriteLine("\nStack Operations Menu:");
            Console.WriteLine("1. Push");
            Console.WriteLine("2. Pop");
            Console.WriteLine("3. Display");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            string choiceInput = Console.ReadLine();

            if (!int.TryParse(choiceInput, out int choice))
            {
                Console.WriteLine("Invalid choice! Enter a number between 1-4.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter value to push: ");
                    string valueInput = Console.ReadLine();
                    if (int.TryParse(valueInput, out int value))
                    {
                        stack.Push(value);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter an integer.");
                    }
                    break;

                case 2:
                    stack.Pop();
                    break;

                case 3:
                    stack.Display();
                    break;

                case 4:
                    Console.WriteLine("Exiting program...");
                    return;

                default:
                    Console.WriteLine("Invalid choice! Enter a number between 1-4.");
                    break;
            }
        }
    }
}
