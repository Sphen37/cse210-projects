using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new();
        videos.Add(new Video("NEW IPHONE JUST DROPPED!!","Steven Jobs", 240));
        videos.Add(new Video("music to enter flowstate","musicguy", 6000));
        videos.Add(new Video("Trickshot Compilation","ThePerfectDudes", 60));
        videos[0]._comments.Add(new Comment("IPHONELOVER27","Lets gooooooooo!"));
        videos[0]._comments.Add(new Comment("HATER2345132","All the Iphones have been the exact same for the last 20 years this is completely pointless and just a way to steal more money from the working class."));
        videos[0]._comments.Add(new Comment("thatguy","Didn't know a new one was coming out, nice"));
        videos[1]._comments.Add(new Comment("themusicguylover","I AM SO FOCUSED RIGHT NOW THANK YOU MUSICGUY!"));
        videos[1]._comments.Add(new Comment("musicconnoisseur","this is so soothing I might take a nap"));
        videos[1]._comments.Add(new Comment("musicman","This music is mid, c'mon who listens to this crap I can make better"));
        videos[2]._comments.Add(new Comment("trickshotter5362","I've made better shots than that"));
        videos[2]._comments.Add(new Comment("trickshotenjoyer","Nice job! Truly impressive!"));
        videos[2]._comments.Add(new Comment("wanabe-perfect-dude","Yo, can I join yall! I'm pretty good!"));
        videos[2]._comments.Add(new Comment("THEONETRICKSHOTTER","I AM THE GREATEST TRICKSHOTTER OF ALL TIME!!!!!!"));
        foreach(Video video in videos)
        {
            video.Display();
        }
    }
}