using System;
using System.Collections.Generic;

namespace CSC200L_Week9_StackAndQueue
{
    internal class Program
    {
        // =====================================================================
        // TASK 01 & TASK 04: STACK METHODS (FIXED-SIZE ARRAY)
        // =====================================================================

        static bool IsEmpty(int top)
        {
            return top < 0;
        }

        static bool IsFull(int top, int capacity)
        {
            return top >= capacity - 1;
        }

        static int Size(int top)
        {
            return top + 1;
        }

        static bool Push(int[] stack, int capacity, ref int top, int value)
        {
            if (IsFull(top, capacity))
            {
                Console.WriteLine($"[Stack Overflow] Cannot push {value}. Stack is full (capacity = {capacity}).");
                return false;
            }

            top++;
            stack[top] = value;
            return true;
        }

        static bool Pop(int[] stack, ref int top, out int poppedValue)
        {
            if (IsEmpty(top))
            {
                poppedValue = 0;
                Console.WriteLine("[Stack Underflow] Cannot pop. Stack is empty.");
                return false;
            }

            poppedValue = stack[top];
            top--;
            return true;
        }

        static bool Peek(int[] stack, int top, out int topValue)
        {
            if (IsEmpty(top))
            {
                topValue = 0;
                Console.WriteLine("[Stack Empty] Nothing to peek.");
                return false;
            }

            topValue = stack[top];
            return true;
        }

        static void Display(int[] stack, int top)
        {
            if (IsEmpty(top))
            {
                Console.WriteLine("Stack is empty.");
                return;
            }

            Console.Write("Stack (top -> bottom): ");
            for (int i = top; i >= 0; i--)
            {
                Console.Write(stack[i]);
                if (i > 0)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();
        }

        // =====================================================================
        // TASK 02 & TASK 04: QUEUE METHODS (FIXED-SIZE ARRAY)
        // =====================================================================

        static bool IsEmpty(int front, int rear)
        {
            return front == -1 || front > rear;
        }

        static bool IsFull(int rear, int capacity)
        {
            return rear >= capacity - 1;
        }

        static int Size(int front, int rear)
        {
            if (IsEmpty(front, rear))
            {
                return 0;
            }
            return rear - front + 1;
        }

        static bool Enqueue(int[] queue, int capacity, ref int front, ref int rear, int value)
        {
            if (IsFull(rear, capacity))
            {
                Console.WriteLine($"[Queue Overflow] Cannot enqueue {value}. Queue is full (capacity = {capacity}).");
                return false;
            }

            if (front == -1)
            {
                front = 0;
            }

            rear++;
            queue[rear] = value;
            return true;
        }

        static bool Dequeue(int[] queue, ref int front, ref int rear, out int removedValue)
        {
            if (IsEmpty(front, rear))
            {
                removedValue = 0;
                Console.WriteLine("[Queue Underflow] Cannot dequeue. Queue is empty.");
                return false;
            }

            removedValue = queue[front];
            front++;

            if (front > rear)
            {
                front = -1;
                rear = -1;
            }

            return true;
        }

        static bool Peek(int[] queue, int front, int rear, out int frontValue)
        {
            if (IsEmpty(front, rear))
            {
                frontValue = 0;
                Console.WriteLine("[Queue Empty] Nothing to peek.");
                return false;
            }

            frontValue = queue[front];
            return true;
        }

        static void Display(int[] queue, int front, int rear)
        {
            if (IsEmpty(front, rear))
            {
                Console.WriteLine("Queue is empty.");
                return;
            }

            Console.Write("Queue (front -> rear): ");
            for (int i = front; i <= rear; i++)
            {
                Console.Write(queue[i]);
                if (i < rear)
                {
                    Console.Write(" -> ");
                }
            }
            Console.WriteLine();
        }

        // =====================================================================
        // TASK 01 RUNNER: STACK TEST CASES
        // =====================================================================

        static void RunTask01StackDemo()
        {
            Console.WriteLine("\n--- Task 01: Stack (Capacity = 10) ---");
            int capacity = 10;
            int[] stack = new int[capacity];
            int top = -1;

            int[] valuesToPush = { 10, 20, 30, 40, 50 };
            foreach (int val in valuesToPush)
            {
                Push(stack, capacity, ref top, val);
            }
            Console.WriteLine("After pushing 10, 20, 30, 40, 50:");
            Display(stack, top);

            if (Peek(stack, top, out int peekVal))
            {
                Console.WriteLine($"Peek result: {peekVal}");
            }

            if (Pop(stack, ref top, out int pop1))
            {
                Console.WriteLine($"Popped: {pop1}");
            }

            if (Pop(stack, ref top, out int pop2))
            {
                Console.WriteLine($"Popped: {pop2}");
            }

            Console.WriteLine("Final display after 2 pops:");
            Display(stack, top);
        }

        // =====================================================================
        // TASK 02 RUNNER: QUEUE TEST CASES
        // =====================================================================

        static void RunTask02QueueDemo()
        {
            Console.WriteLine("\n--- Task 02: Queue (Capacity = 10) ---");
            int capacity = 10;
            int[] queue = new int[capacity];
            int front = -1;
            int rear = -1;

            int[] valuesToEnqueue = { 10, 20, 30, 40, 50 };
            foreach (int val in valuesToEnqueue)
            {
                Enqueue(queue, capacity, ref front, ref rear, val);
            }
            Console.WriteLine("After enqueueing 10, 20, 30, 40, 50:");
            Display(queue, front, rear);

            if (Peek(queue, front, rear, out int peekVal))
            {
                Console.WriteLine($"Peek result: {peekVal}");
            }

            if (Dequeue(queue, ref front, ref rear, out int deq1))
            {
                Console.WriteLine($"Dequeued: {deq1}");
            }

            if (Dequeue(queue, ref front, ref rear, out int deq2))
            {
                Console.WriteLine($"Dequeued: {deq2}");
            }

            Console.WriteLine("Final display after 2 dequeues:");
            Display(queue, front, rear);
        }

        // =====================================================================
        // TASK 03: MENU-DRIVEN STACK AND QUEUE + 10+ OPERATION DEMO
        // =====================================================================

        static void RunTask03Menu()
        {
            const int capacity = 10;
            int[] stack = new int[capacity];
            int top = -1;

            int[] queue = new int[capacity];
            int front = -1;
            int rear = -1;

            while (true)
            {
                Console.WriteLine("\n--- Task 03: Menu-Driven Stack & Queue ---");
                Console.WriteLine("1. Stack Push");
                Console.WriteLine("2. Stack Pop");
                Console.WriteLine("3. Stack Peek");
                Console.WriteLine("4. Stack Display");
                Console.WriteLine("5. Stack Status (Empty / Full / Size)");
                Console.WriteLine("6. Queue Enqueue");
                Console.WriteLine("7. Queue Dequeue");
                Console.WriteLine("8. Queue Peek");
                Console.WriteLine("9. Queue Display");
                Console.WriteLine("10. Queue Status (Empty / Full / Size)");
                Console.WriteLine("11. Run Automated 10+ Operations & Edge-Case Demo");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter value to push: ");
                        if (int.TryParse(Console.ReadLine(), out int pushVal))
                        {
                            if (Push(stack, capacity, ref top, pushVal))
                                Console.WriteLine($"Pushed {pushVal}.");
                            Display(stack, top);
                        }
                        else
                        {
                            Console.WriteLine("Invalid integer.");
                        }
                        break;

                    case "2":
                        if (Pop(stack, ref top, out int poppedVal))
                            Console.WriteLine($"Popped {poppedVal}.");
                        Display(stack, top);
                        break;

                    case "3":
                        if (Peek(stack, top, out int sPeek))
                            Console.WriteLine($"Stack top: {sPeek}");
                        break;

                    case "4":
                        Display(stack, top);
                        break;

                    case "5":
                        Console.WriteLine($"Stack Empty: {IsEmpty(top)} | Full: {IsFull(top, capacity)} | Size: {Size(top)}/{capacity}");
                        break;

                    case "6":
                        Console.Write("Enter value to enqueue: ");
                        if (int.TryParse(Console.ReadLine(), out int enqVal))
                        {
                            if (Enqueue(queue, capacity, ref front, ref rear, enqVal))
                                Console.WriteLine($"Enqueued {enqVal}.");
                            Display(queue, front, rear);
                        }
                        else
                        {
                            Console.WriteLine("Invalid integer.");
                        }
                        break;

                    case "7":
                        if (Dequeue(queue, ref front, ref rear, out int deqVal))
                            Console.WriteLine($"Dequeued {deqVal}.");
                        Display(queue, front, rear);
                        break;

                    case "8":
                        if (Peek(queue, front, rear, out int qPeek))
                            Console.WriteLine($"Queue front: {qPeek}");
                        break;

                    case "9":
                        Display(queue, front, rear);
                        break;

                    case "10":
                        Console.WriteLine($"Queue Empty: {IsEmpty(front, rear)} | Full: {IsFull(rear, capacity)} | Size: {Size(front, rear)}/{capacity}");
                        break;

                    case "11":
                        RunTask03AutomatedOperations();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        static void RunTask03AutomatedOperations()
        {
            Console.WriteLine("\nRunning Automated 14-Step Operations & Edge-Case Check:");
            const int cap = 5;
            int[] s = new int[cap];
            int top = -1;
            int[] q = new int[cap];
            int front = -1, rear = -1;

            // 1. Underflow on empty stack
            Pop(s, ref top, out _);
            // 2-6. Push 5 items (reaches capacity)
            for (int i = 1; i <= 5; i++)
            {
                Push(s, cap, ref top, i * 10);
                Display(s, top);
            }
            // 7. Overflow on full stack
            Push(s, cap, ref top, 60);
            // 8-9. Pop two items
            Pop(s, ref top, out _);
            Pop(s, ref top, out _);
            Display(s, top);

            // 10. Underflow on empty queue
            Dequeue(q, ref front, ref rear, out _);
            // 11-13. Enqueue 3 items
            Enqueue(q, cap, ref front, ref rear, 100);
            Enqueue(q, cap, ref front, ref rear, 200);
            Enqueue(q, cap, ref front, ref rear, 300);
            Display(q, front, rear);
            // 14. Dequeue 1 item
            Dequeue(q, ref front, ref rear, out _);
            Display(q, front, rear);
        }

        // =====================================================================
        // TASK 04: TIME & SPACE COMPLEXITY ANALYSIS SUMMARY
        // =====================================================================

        static void PrintTask04ComplexityAnalysis()
        {
            Console.WriteLine("\n--- Task 04: Time & Space Complexity Analysis ---");
            Console.WriteLine("Stack (Array-Based, Capacity n):");
            Console.WriteLine("  Push(x)    : Time O(1) | Space O(1) auxiliary (O(n) total array)");
            Console.WriteLine("  Pop()      : Time O(1) | Space O(1) auxiliary");
            Console.WriteLine("  Peek()     : Time O(1) | Space O(1) auxiliary");
            Console.WriteLine("  Size()     : Time O(1) | Space O(1) auxiliary");
            Console.WriteLine("  Overflow   : Occurs when top == capacity - 1 and Push is called.");
            Console.WriteLine("  Underflow  : Occurs when top == -1 and Pop/Peek is called.");

            Console.WriteLine("\nQueue (Array-Based, Capacity n):");
            Console.WriteLine("  Enqueue(x) : Time O(1) | Space O(1) auxiliary (O(n) total array)");
            Console.WriteLine("  Dequeue()  : Time O(1) | Space O(1) auxiliary");
            Console.WriteLine("  Peek()     : Time O(1) | Space O(1) auxiliary");
            Console.WriteLine("  Size()     : Time O(1) | Space O(1) auxiliary");
            Console.WriteLine("  Overflow   : Occurs when rear == capacity - 1 and Enqueue is called.");
            Console.WriteLine("  Underflow  : Occurs when queue is empty (front == -1 or front > rear) and Dequeue/Peek is called.");
        }

        // =====================================================================
        // TASK 05: STACK - BALANCED PARENTHESES CHECKER
        // =====================================================================

        static bool IsMatchingPair(char open, char close)
        {
            return (open == '(' && close == ')') ||
                   (open == '{' && close == '}') ||
                   (open == '[' && close == ']');
        }

        static bool IsBalancedParentheses(string expression)
        {
            int capacity = Math.Max(1, expression.Length);
            char[] bracketStack = new char[capacity];
            int top = -1;

            foreach (char ch in expression)
            {
                if (ch == '(' || ch == '{' || ch == '[')
                {
                    top++;
                    bracketStack[top] = ch;
                }
                else if (ch == ')' || ch == '}' || ch == ']')
                {
                    if (top < 0)
                    {
                        return false;
                    }

                    char openBracket = bracketStack[top];
                    top--;

                    if (!IsMatchingPair(openBracket, ch))
                    {
                        return false;
                    }
                }
            }

            return top < 0;
        }

        static void RunTask05BalancedParenthesesDemo()
        {
            Console.WriteLine("\n--- Task 05: Balanced Parentheses Checker ---");
            string[] testInputs = { "{[()]}", "{[(])}", "((()))", "(()" };

            foreach (string expr in testInputs)
            {
                bool balanced = IsBalancedParentheses(expr);
                Console.WriteLine($"Input: {expr,-10} -> {(balanced ? "Balanced" : "Not Balanced")}");
            }

            Console.Write("Enter custom expression to check (or press Enter to skip): ");
            string? custom = Console.ReadLine();
            if (!string.IsNullOrEmpty(custom))
            {
                Console.WriteLine($"Input: {custom} -> {(IsBalancedParentheses(custom) ? "Balanced" : "Not Balanced")}");
            }
        }

        // =====================================================================
        // TASK 06: QUEUE - TICKET BOOKING SYSTEM (CAPACITY = 20)
        // =====================================================================

        static bool EnqueueCustomer(string[] bookings, int capacity, ref int front, ref int rear, string customerName)
        {
            if (rear >= capacity - 1)
            {
                Console.WriteLine($"[Booking Overflow] Cannot add '{customerName}'. Waiting queue is full (capacity = {capacity}).");
                return false;
            }

            if (front == -1)
            {
                front = 0;
            }

            rear++;
            bookings[rear] = customerName;
            Console.WriteLine($"Enqueued customer: {customerName} (Waiting count: {rear - front + 1})");
            return true;
        }

        static bool DequeueCustomer(string[] bookings, ref int front, ref int rear, out string servedCustomer)
        {
            if (front == -1 || front > rear)
            {
                servedCustomer = string.Empty;
                Console.WriteLine("[Booking Underflow] No customers in queue to serve.");
                return false;
            }

            servedCustomer = bookings[front];
            front++;
            Console.WriteLine($"Served & dequeued customer: {servedCustomer}");

            if (front > rear)
            {
                front = -1;
                rear = -1;
            }

            return true;
        }

        static bool PeekNextCustomer(string[] bookings, int front, int rear, out string nextCustomer)
        {
            if (front == -1 || front > rear)
            {
                nextCustomer = string.Empty;
                Console.WriteLine("[Queue Empty] No next customer waiting.");
                return false;
            }

            nextCustomer = bookings[front];
            Console.WriteLine($"Next customer (Peek): {nextCustomer}");
            return true;
        }

        static void DisplayWaitingQueue(string[] bookings, int front, int rear)
        {
            if (front == -1 || front > rear)
            {
                Console.WriteLine("Current Waiting Queue: [Empty]");
                return;
            }

            Console.Write("Current Waiting Queue (front -> rear): ");
            for (int i = front; i <= rear; i++)
            {
                Console.Write(bookings[i]);
                if (i < rear)
                {
                    Console.Write(" -> ");
                }
            }
            Console.WriteLine();
        }

        static void RunTask06TicketBookingDemo()
        {
            Console.WriteLine("\n--- Task 06: Ticket Booking System (Capacity = 20) ---");
            const int capacity = 20;
            string[] bookings = new string[capacity];
            int front = -1;
            int rear = -1;

            // Attempt dequeue on empty queue
            Console.WriteLine("[Edge Case: Dequeue on empty queue]");
            DequeueCustomer(bookings, ref front, ref rear, out _);
            DisplayWaitingQueue(bookings, front, rear);

            // 10 enqueue operations
            Console.WriteLine("\n[Step: 10 Enqueue Operations]");
            for (int i = 1; i <= 10; i++)
            {
                EnqueueCustomer(bookings, capacity, ref front, ref rear, $"Customer_{i}");
                DisplayWaitingQueue(bookings, front, rear);
            }

            // 3 dequeue operations
            Console.WriteLine("\n[Step: 3 Dequeue Operations]");
            for (int i = 1; i <= 3; i++)
            {
                DequeueCustomer(bookings, ref front, ref rear, out _);
                DisplayWaitingQueue(bookings, front, rear);
            }

            // 2 peek operations
            Console.WriteLine("\n[Step: 2 Peek Operations]");
            for (int i = 1; i <= 2; i++)
            {
                PeekNextCustomer(bookings, front, rear, out _);
                DisplayWaitingQueue(bookings, front, rear);
            }

            // Attempt enqueue when queue is full (fill remaining slots past index 19)
            Console.WriteLine("\n[Edge Case: Fill to Capacity 20 and Test Overflow]");
            int currentCount = (front == -1 || front > rear) ? 0 : (rear - front + 1);
            int remainingSlotsToRearEnd = capacity - 1 - rear;
            for (int i = 1; i <= remainingSlotsToRearEnd; i++)
            {
                EnqueueCustomer(bookings, capacity, ref front, ref rear, $"ExtraCustomer_{i}");
            }
            DisplayWaitingQueue(bookings, front, rear);
            EnqueueCustomer(bookings, capacity, ref front, ref rear, "OverflowCustomer");
            Console.WriteLine($"Active customers currently in queue: {currentCount + remainingSlotsToRearEnd}");
        }

        // =====================================================================
        // MAIN ENTRY POINT
        // =====================================================================

        static void RunAllTasks()
        {
            RunTask01StackDemo();
            RunTask02QueueDemo();
            RunTask03AutomatedOperations();
            PrintTask04ComplexityAnalysis();
            RunTask05BalancedParenthesesDemo();
            RunTask06TicketBookingDemo();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n========================================================");
                Console.WriteLine(" CSC-200L Week 9: Stack & Queue (Single-File Program)");
                Console.WriteLine("========================================================");
                Console.WriteLine("1. Run Task 01 (Stack - Capacity 10)");
                Console.WriteLine("2. Run Task 02 (Queue - Capacity 10)");
                Console.WriteLine("3. Run Task 03 (Interactive Menu & 10+ Ops Demo)");
                Console.WriteLine("4. Run Task 04 (Time & Space Complexity Analysis)");
                Console.WriteLine("5. Run Task 05 (Balanced Parentheses Checker)");
                Console.WriteLine("6. Run Task 06 (Ticket Booking System - Capacity 20)");
                Console.WriteLine("7. Run All Tasks (01 to 06)");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string? input = Console.ReadLine()?.Trim();

                switch (input)
                {
                    case "1":
                        RunTask01StackDemo();
                        break;
                    case "2":
                        RunTask02QueueDemo();
                        break;
                    case "3":
                        RunTask03Menu();
                        break;
                    case "4":
                        PrintTask04ComplexityAnalysis();
                        break;
                    case "5":
                        RunTask05BalancedParenthesesDemo();
                        break;
                    case "6":
                        RunTask06TicketBookingDemo();
                        break;
                    case "7":
                        RunAllTasks();
                        break;
                    case "0":
                        Console.WriteLine("Exiting program...");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please enter 0-7.");
                        break;
                }
            }
        }
    }
}