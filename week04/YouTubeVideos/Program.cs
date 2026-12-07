using System;

class Program
{
    static void Main(string[] args)
    {
           // First video
        Video video1 = new Video(
            "Learning C# Programming",
            "Allen Tutorials",
            600
        );

        video1.AddComment(new Comment("Joan", "This tutorial is very helpful."));
        video1.AddComment(new Comment("Peter", "I learned a lot about C#."));
        video1.AddComment(new Comment("Mary", "Thank you for sharing."));
        video1.AddComment(new Comment("David", "Great programming lesson."));

        // Second video
        Video video2 = new Video(
            "Introduction to Python",
            "Code Academy",
            450
        );

        video2.AddComment(new Comment("Sarah", "Python is easy to understand."));
        video2.AddComment(new Comment("John", "Great explanation."));
        video2.AddComment(new Comment("Grace", "I enjoyed this lesson."));
        video2.AddComment(new Comment("James", "Very informative video."));

        // Third video
        Video video3 = new Video(
            "Web Development Basics",
            "Tech World",
            720
        );

        video3.AddComment(new Comment("Alice", "HTML and CSS are interesting."));
        video3.AddComment(new Comment("Michael", "This helped me understand web development."));
        video3.AddComment(new Comment("Paul", "I look forward to more tutorials."));
        video3.AddComment(new Comment("Jane", "Excellent explanation."));

        // Fourth video
        Video video4 = new Video(
            "Introduction to Computer Science",
            "Learn With Us",
            540
        );

        video4.AddComment(new Comment("Peter", "A very useful introduction."));
        video4.AddComment(new Comment("Joan", "I learned something new today."));
        video4.AddComment(new Comment("Sarah", "Keep up the good work."));
        video4.AddComment(new Comment("Daniel", "Thanks for this lesson."));

        // Store all videos in a list
        List<Video> videos = new List<Video>
        {
            video1,
            video2,
            video3,
            video4
        };

        // Display video information and comments
        foreach (Video video in videos)
        {
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLength()} seconds");
            Console.WriteLine($"Number of Comments: {video.GetNumberOfComments()}");

            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine(
                    $"{comment.GetName()}: {comment.GetText()}"
                );
            }

            Console.WriteLine();
        }
    }
}