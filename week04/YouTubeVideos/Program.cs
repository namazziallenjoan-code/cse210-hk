using System;

class Program
{
    static void Main(string[] args)
    {
    // Create the first video
        Video video1 = new Video(
            "Learning C# Programming",
            "Allen Tutorials",
            600
        );

        video1.AddComment(new Comment("Joan", "Very helpful tutorial!"));
        video1.AddComment(new Comment("Peter", "I learned something new."));
        video1.AddComment(new Comment("Mary", "Please make more videos."));

        // Create the second video
        Video video2 = new Video(
            "Introduction to Web Development",
            "Code Academy",
            850
        );

        video2.AddComment(new Comment("Sarah", "I love learning HTML and CSS."));
        video2.AddComment(new Comment("David", "This was easy to understand."));
        video2.AddComment(new Comment("James", "Great explanation!"));

        // Create the third video
        Video video3 = new Video(
            "How to Build Your First Website",
            "Web Design School",
            720
        );

        video3.AddComment(new Comment("Alice", "I built my first website!"));
        video3.AddComment(new Comment("John", "Thank you for sharing."));
        video3.AddComment(new Comment("Grace", "Very informative lesson."));
        video3.AddComment(new Comment("Daniel", "Looking forward to the next lesson."));

        // Create the fourth video
        Video video4 = new Video(
            "Introduction to Python Programming",
            "Programming World",
            900
        );

        video4.AddComment(new Comment("Michael", "Python is interesting."));
        video4.AddComment(new Comment("Linda", "I understand variables now."));
        video4.AddComment(new Comment("Robert", "Excellent tutorial!"));

        // Store all videos in a list
        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        // Display all videos and their comments
        foreach (Video video in videos)
        {
            video.DisplayVideo();
        }  
     
    }
}