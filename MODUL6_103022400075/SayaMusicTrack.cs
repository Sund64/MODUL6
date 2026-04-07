using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace MODUL6_103022400075
{
    public class SayaMusicTrack
    {
        private int id;
        private int playCount;
        public string title;

        public SayaMusicTrack(string title)
        {
            if (title == null)
                throw new ArgumentException("Precondition gagal: Judul tidak boleh null.");
            if (title.Length > 200)
                throw new ArgumentException("Precondition gagal: Judul maksimal 200 karakter.");

            Random random = new Random();
            this.id = random.Next(10000, 99999);
            this.title = title;
            this.playCount = 0;
        }
        public void IncreasePlayCount(int playCount)
        {
            if (playCount < 0)
                throw new ArgumentException("Precondition gagal: Play count tidak boleh negatif.");
            if (playCount > 25000)
                throw new ArgumentException("Precondition gagal: Play count tidak boleh melebihi 25.000.");
            try
            {
                checked
                {
                    this.playCount = playCount;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Terjadi Overflow pada PlayCount.");

                //playCount = 1;
            }
        }
        
        public int GetPlayCount()
        {
            return playCount;
        }
        public void PrintTrackDetails()
        {
            Console.WriteLine($"Track ID: {id}, Title: {title}, Play Count: {playCount}");
        }
    }
}
