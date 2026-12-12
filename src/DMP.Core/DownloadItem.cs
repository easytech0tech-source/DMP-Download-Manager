using System;

namespace DMP.Core
{
    public class DownloadItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Url { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string SavePath { get; set; } = string.Empty;
        public long TotalBytes { get; set; }
        public long DownloadedBytes { get; set; }
        public string Status { get; set; } = "Pending";
        public double Progress
        {
            get { return TotalBytes > 0 ? (double)DownloadedBytes / TotalBytes * 100 : 0; }
        }
    }
}