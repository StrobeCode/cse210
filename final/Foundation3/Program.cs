using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address(
            "525 S Center St", "Rexburg", "Idaho", "USA");

        Address receptionAddress = new Address(
            "123 Main St", "Idaho Falls", "Idaho", "USA");

        Address outdoorAddress = new Address(
            "100 Park St", "Rexburg", "Idaho", "USA");

        Lecture lecture = new Lecture(
            "Neuroscience Lecture",
            "Learn about current neuroscience research.",
            "January 15, 2027",
            "6:00 PM",
            lectureAddress,
            "Dr. Smith",
            100);

        Reception reception = new Reception(
            "Wedding Reception",
            "Celebrate with friends and family.",
            "January 20, 2027",
            "5:00 PM",
            receptionAddress,
            "rsvp@example.com");

        OutdoorGathering gathering = new OutdoorGathering(
            "Community Picnic",
            "Enjoy food, games, and outdoor activities.",
            "June 10, 2027",
            "12:00 PM",
            outdoorAddress,
            "Sunny, 75 degrees");

        List<Event> events = new List<Event>();

        events.Add(lecture);
        events.Add(reception);
        events.Add(gathering);

        foreach (Event eventItem in events)
        {
            Console.WriteLine("Standard Details:");
            Console.WriteLine(eventItem.GetStandardDetails());
            Console.WriteLine();

            Console.WriteLine("Full Details:");
            Console.WriteLine(eventItem.GetFullDetails());
            Console.WriteLine();

            Console.WriteLine("Short Description:");
            Console.WriteLine(eventItem.GetShortDescription());

            Console.WriteLine("------------------------------");
            Console.WriteLine();
        }
    }
}