using Folder_Weigher;

var weigher = new FolderWeigher();

Console.WriteLine("Premi invio per vedere il peso totale di file e cartelle");
Console.ReadLine();
long total = weigher.GetFolderSize(@"C:\");
Console.WriteLine($"Peso totale: {total} bytes.");
