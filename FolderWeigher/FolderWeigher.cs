namespace Folder_Weigher
{
    public class FolderWeigher
    {
        public long GetFolderSize(string path)
        {
            long size = 0;

            try
            {
                foreach (string file in Directory.GetFiles(path))
                {
                    size += new FileInfo(file).Length;
                }

                foreach(string dir in Directory.GetDirectories(path))
                {
                    size += GetFolderSize(dir);
                }
            }
            catch
            {
                // cartella non accessibile
            }

            return size;
        }
    }
}
