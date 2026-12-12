using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using DMP.Core;

namespace DMP.UI
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<DownloadItem> _downloads;
        private readonly DownloadEngine _engine;
        private CancellationTokenSource _cts;

        public MainWindow()
        {
            InitializeComponent();
            _downloads = new ObservableCollection<DownloadItem>();
            _engine = new DownloadEngine();
            DownloadsGrid.ItemsSource = _downloads;
        }

        private async void AddUrl_Click(object sender, RoutedEventArgs e)
        {
            var url = UrlBox.Text.Trim();
            if (string.IsNullOrEmpty(url))
                return;

            var item = new DownloadItem { Url = url, FileName = "Fetching..." };
            _downloads.Add(item);
            UrlBox.Clear();

            _cts = new CancellationTokenSource();

            var progress = new Progress<DownloadItem>(updated =>
            {
                var index = _downloads.IndexOf(item);
                if (index >= 0)
                    _downloads[index] = updated;
            });

            await Task.Run(() => _engine.DownloadAsync(item, progress, _cts.Token));
        }

        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            if (_cts != null)
            {
                _cts.Cancel();
                StatusText.Text = "Download stopped.";
            }
        }
    }
}
