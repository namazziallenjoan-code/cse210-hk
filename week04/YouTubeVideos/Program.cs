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
            "Introduction to Python",
            "Code Academy",
            450
        );

        video2.AddComment(new Comment("Sarah", "Python is interesting."));
        video2.AddComment(new Comment("David", "Great explanation!"));
        video2.AddComment(new Comment("John", "Thank you for sharing."));

        // Create the third video
        Video video3 = new Video(
            "Web Development Basics",
            "Tech World",
            720
        );

        video3.AddComment(new Comment("Grace", "I love web development."));
        video3.AddComment(new Comment("James", "This was easy to follow."));
        video3.AddComment(new Comment("Anna", "Excellent content!"));

        // Create the fourth video
        Video video4 = new Video(
            "Introduction to HTML and CSS",
            "Web Skills",
            500
        );

        video4.AddComment(new Comment("Michael", "Very informative."));
        video4.AddComment(new Comment("Linda", "I enjoyed this lesson."));
        video4.AddComment(new Comment("Brian", "Looking forward to more."));

        // Store all videos in a list
        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        // Display information for every video
        foreach (Video video in videos)
        {
            video.DisplayVideoInfo();
        }
     
    }
}