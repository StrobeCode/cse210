using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video(
            "How to Bench Press", "Jackson", 480);

        video1.AddComment(new Comment(
            "James", "This helped me improve my form."));
        video1.AddComment(new Comment(
            "Tyler", "Great explanation."));
        video1.AddComment(new Comment(
            "Ryan", "I will try this next workout."));

        Video video2 = new Video(
            "How to Cook a Steak", "Michael", 600);

        video2.AddComment(new Comment(
            "Alex", "The steak looks really good."));
        video2.AddComment(new Comment(
            "David", "I tried this recipe yesterday."));
        video2.AddComment(new Comment(
            "Sam", "Thanks for the cooking tips."));

        Video video3 = new Video(
            "Introduction to C#", "Daniel", 900);

        video3.AddComment(new Comment(
            "Chris", "This made classes easier to understand."));
        video3.AddComment(new Comment(
            "Matt", "Very helpful video."));
        video3.AddComment(new Comment(
            "Josh", "Please make more programming videos."));

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.DisplayVideo();
        }
    }
}