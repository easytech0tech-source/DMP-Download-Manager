using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Windows;
using DMP.Core;

namespace DMP.UI
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<DownloadItem> _downloads = new ObservableCollection<DownloadItem>();
        private readonly DownloadEngine _engine = new DownloadEngine();

        public MainWindow()
        {
            InitializeComponent();
            DownloadsGrid.ItemsSource = _downloads;
        }

        private async void AddUrl_Click(object sender, RoutedEventArgs e)
        {
            var url = UrlBox.Text.Trim();
            if (string.IsNullOrEmpty(url)) return;

            var item = new DownloadItem { Url = url, FileName = "file.bin" };
            _downloads.Add(item);
            UrlBox.Clear();

            var progress = new Progress<DownloadItem>(updated =>
            {
                var index = _downloads.IndexOf(item);
                if (index >= 0) _downloads[index] = updated;
            });

            await _engine.DownloadAsync(item, progress, CancellationToken.None);
        }
    }
}
