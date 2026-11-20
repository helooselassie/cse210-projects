using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the YouTubeVideos Project.");

        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("Unboxing the Latest Smartphone", "TechWithKofi", 612);
        video1.AddComment(new Comment("Ama", "Great review, the camera looks amazing!"));
        video1.AddComment(new Comment("Kwame", "Where can I buy this in Accra?"));
        video1.AddComment(new Comment("Esi", "Battery life seems really impressive."));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Home Workout in 15 Minutes", "FitLife Ghana", 905);
        video2.AddComment(new Comment("Yaw", "Did this every morning this week. Feeling stronger!"));
        video2.AddComment(new Comment("Abena", "Love the water bottle you used."));
        video2.AddComment(new Comment("Kojo", "Please do a leg day version next."));
        video2.AddComment(new Comment("Efua", "Perfect for beginners."));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("Jollof Rice Cooking Challenge", "Chef Adwoa", 1280);
        video3.AddComment(new Comment("Nana", "That pot looks so good!"));
        video3.AddComment(new Comment("Selorm", "Which brand of rice did you use?"));
        video3.AddComment(new Comment("Mensah", "I'm so hungry now."));
        videos.Add(video3);

        // Video 4
        Video video4 = new Video("Best Budget Headphones Compared", "SoundCheck", 744);
        video4.AddComment(new Comment("Dede", "Thanks, the comparison chart helped a lot."));
        video4.AddComment(new Comment("Kofi", "The second pair has the best bass."));
        video4.AddComment(new Comment("Akosua", "Can you review wireless earbuds next?"));
        videos.Add(video4);

        // Display everything
        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLengthInSeconds()} seconds");
            Console.WriteLine($"Number of Comments: {video.GetNumberOfComments()}");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"  {comment.GetName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}