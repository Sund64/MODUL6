using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace MODUL6_103022400075
{
    public class SayaMusicUser
    {
        private int id;
        public string Username { get; private set; }
        private List<SayaMusicTrack> uploadedTracks;
        public SayaMusicUser(string username)
        {
            if (username == null)
                throw new ArgumentException("Precondition gagal: Username tidak boleh null.");
            if (username.Length > 100)
                throw new ArgumentException("Precondition gagal: Username maksimal 100 karakter.");
            Random random = new Random();
            this.id = random.Next(10000, 99999);
            this.Username = username;
            this.uploadedTracks = new List<SayaMusicTrack>();
        }
        public int GetTotalPlayCount()
        {
            int total = 0;
            foreach (var track in uploadedTracks)
            {
                total += track.GetPlayCount();
               // totalint total = 0
            }


            return total;
        }
        public void AddTrack(SayaMusicTrack track)
        {
            if (track == null)
                throw new ArgumentException("Precondition gagal: Track tidak boleh null.");
            if (track.GetPlayCount() == int.MaxValue)
            {
                throw new ArgumentException("Precondition gagal: Play count tidak boleh melebihi int.MaxValue.");
            }
            uploadedTracks.Add(track);
        }
        public void PrintAllTracks()
        {
            Console.WriteLine($"User: {Username}");
            int maxPrint = uploadedTracks.Count > 10 ? 10 : uploadedTracks.Count;
            for (int i = 0; i < uploadedTracks.Count; i++)
            {
                Console.WriteLine($"Track {i + 1} Judul: {uploadedTracks[i].title}");
            }
        }
    }
}
