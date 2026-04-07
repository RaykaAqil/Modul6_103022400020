using System.Runtime.CompilerServices;

public class SayaMusicUser
{
    private int id;
    public String username;
    private List<SayaMusicTrack> uploadedTracks ;

    public SayaMusicUser(String Username)
    {
        this.username = Username;
        Random random = new Random();
        this.id = random.Next(10000, 100000);

        this.uploadedTracks = new List<SayaMusicTrack>();
    }

    public int GetTotalPlayCount()
    {
        int totalCount = 0;

        foreach (var track in this.uploadedTracks) {
            totalCount += track.getPlayCount();
        }
        return totalCount;
    }

    public void AddTrack(SayaMusicTrack track)
    {
        this.uploadedTracks.Add(track);
    }

    public void PrintAllTracks()
    {
        int num = 0;
        Console.WriteLine("\nUsername: " + this.username);
        foreach (var item in uploadedTracks)
        {
            Console.WriteLine("Track: " + (num + 1) + " judul " + item.title);
        }
    }
}

public class SayaMusicTrack
{
    private int id;
    public String title;
    private int playCount;

    public SayaMusicTrack(String title)
    {
        this.title = title;
        Random random = new Random();
        this.id = random.Next(10000,100000);

        this.playCount = 0;
    }

    public void IncreasePlayCount(int count)
    {
        int currentCount = this.playCount;
        currentCount += count;
        this.playCount = currentCount;
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine("ID: " + this.id);
        Console.WriteLine("Judul lagu: " + this.title);
        Console.WriteLine("Play Count: " + this.playCount);
    }
    public int getPlayCount()
    {
        return playCount;
    }
}

public class main
{
    public static void Main(String[] args)
    {
        SayaMusicTrack track1 = new SayaMusicTrack("Andai kau tau");
        SayaMusicUser user1 = new SayaMusicUser("Ujang");
        user1.AddTrack(track1);
        Console.WriteLine("Informasi awal: ");
        track1.IncreasePlayCount(100);
        track1.PrintTrackDetails();

        SayaMusicTrack track2 = new SayaMusicTrack("Monokrom");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track2);
        track2.IncreasePlayCount(100);
        track2.PrintTrackDetails();

        SayaMusicTrack track3 = new SayaMusicTrack("Remaja");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track3);
        track3.IncreasePlayCount(100);
        track3.PrintTrackDetails();

        SayaMusicTrack track4 = new SayaMusicTrack("Tick tack");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track4);
        track4.IncreasePlayCount(100);
        track4.PrintTrackDetails();

        SayaMusicTrack track5 = new SayaMusicTrack("Risk it all");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track5);
        track5.IncreasePlayCount(100);
        track5.PrintTrackDetails();

        SayaMusicTrack track6 = new SayaMusicTrack("Kita ke sana");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track6);
        track6.IncreasePlayCount(100);
        track6.PrintTrackDetails();

        SayaMusicTrack track7 = new SayaMusicTrack("Rude");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track7);
        track7.IncreasePlayCount(100);
        track7.PrintTrackDetails();

        SayaMusicTrack track8 = new SayaMusicTrack("The chase");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track8);
        track8.IncreasePlayCount(100);
        track8.PrintTrackDetails();

        SayaMusicTrack track9 = new SayaMusicTrack("Magnetic");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track9);
        track9.IncreasePlayCount(100);
        track9.PrintTrackDetails();

        SayaMusicTrack track10 = new SayaMusicTrack("Nina");
        Console.WriteLine("\nInformasi awal: ");
        user1.AddTrack(track10);
        track10.IncreasePlayCount(100);
        track10.PrintTrackDetails();

        user1.PrintAllTracks();

    }
}