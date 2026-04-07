// See https://aka.ms/new-console-template for more information
using MODUL6_103022400075;
using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            SayaMusicUser user = new SayaMusicUser("Chris");
            SayaMusicTrack track1 = new SayaMusicTrack("Finish Me");
            SayaMusicTrack track2 = new SayaMusicTrack("sad");
            SayaMusicTrack track3 = new SayaMusicTrack("Soft");
            SayaMusicTrack track4 = new SayaMusicTrack("Why");
            SayaMusicTrack track5 = new SayaMusicTrack("ILYSB");
            SayaMusicTrack track6 = new SayaMusicTrack("Stuck");
            SayaMusicTrack track7 = new SayaMusicTrack("Mean It");
            SayaMusicTrack track8 = new SayaMusicTrack("13");
            SayaMusicTrack track9 = new SayaMusicTrack("Malibu Nights");
            SayaMusicTrack track10 = new SayaMusicTrack("'Cause You Have To");
            track1.IncreasePlayCount(10);
            track2.IncreasePlayCount(20);
            track3.IncreasePlayCount(30);
            track4.IncreasePlayCount(40);
            track5.IncreasePlayCount(50);
            track6.IncreasePlayCount(60);
            track7.IncreasePlayCount(70);
            track8.IncreasePlayCount(80);
            track9.IncreasePlayCount(90);
            track10.IncreasePlayCount(100);
            user.AddTrack(track1);
            user.AddTrack(track2);
            user.AddTrack(track3);
            user.AddTrack(track4);
            user.AddTrack(track5);
            user.AddTrack(track6);
            user.AddTrack(track7);
            user.AddTrack(track8);
            user.AddTrack(track9);
            user.AddTrack(track10);
            user.PrintAllTracks();
            Console.WriteLine($"Total play count: {user.GetTotalPlayCount()}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
        



