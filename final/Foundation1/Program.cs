using System;

class Program
{
  public static void Main()
    {
        
    Comments comment1 = new Comments("George","Great Video!");
    Comments comment2 = new Comments("Sally","Keep up the great work");
    Comments comment3 = new Comments("Curious","This makes me very concerned");
    Comments comment4 = new Comments("Patrick","No, this is Patrick");
    Comments comment5 = new Comments("Buggybunny","Now do it with ten of them");
    Comments comment6 = new Comments("Speedygonzales","Make it go faster!");
    Comments comment7 = new Comments("Zackattack","Can you make an hour long version?");
    Comments comment8 = new Comments("Lazydude333","I fell asleep to this");
    Comments comment9 = new Comments("WHaaaaa","How does he do it!?");
    Comments comment10 = new Comments("PhysicsDude","Sick flips!");
    
    

    Video video1 = new Video("CSE 111 Tutorial","Teacher", 10);
        video1.Addcomment(comment1);
        video1.Addcomment(comment2);
        video1.Addcomment(comment4);
    Video video2 = new Video("Watch this turbine spin!", "Funguy123", 360);
        video2.Addcomment(comment5);
        video2.Addcomment(comment6);
        video2.Addcomment(comment7);
        video2.Addcomment(comment8);
    Video video3 = new Video("Backflipping 10 times", "Coolertricks", 10);
        video3.Addcomment(comment3);
        video3.Addcomment(comment9);
        video3.Addcomment(comment10);

        video1.Displayinfo();
        video2.Displayinfo();
        video3.Displayinfo();
    }
}