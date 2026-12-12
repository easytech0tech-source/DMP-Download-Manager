using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DMP.Core
{
    public class DownloadEngine
    {
        private static readonly HttpClient _client = new HttpClient();

        public async Task DownloadAsync(
            DownloadItem item,
            IProgress<DownloadItem> progress,
            CancellationToken token)
        {
            try
            {
                item.Status = "Downloading";
                using (var response = await _client.GetAsync(
                    item.Url, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false))
                {
                    response.EnsureSuccessStatusCode();
                    item.TotalBytes = response.Content.Headers.ContentLength ?? 0;

                    if (string.IsNullOrEmpty(item.FileName))
                    {
                        item.FileName = Path.GetFileName(new Uri(item.Url).AbsolutePath);
                        if (string.IsNullOrEmpty(item.FileName))
                            item.FileName = "download.bin";
                    }

                    if (string.IsNullOrEmpty(item.SavePath))
                    {
                        item.SavePath = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                            "Downloads", item.FileName);
                    }

                    using (var contentStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                    using (var fileStream = new FileStream(
                        item.SavePath, FileMode.Create, FileAccess.Write,
                        FileShare.None, 8192, useAsync: true))
                    {
                        var buffer = new byte[8192];
                        int bytesRead;
                        while ((bytesRead = await contentStream
                            .ReadAsync(buffer, 0, buffer.Length, token)
                            .ConfigureAwait(false)) > 0)
                        {
                            await fileStream
                                .WriteAsync(buffer, 0, bytesRead, token)
                                .ConfigureAwait(false);

                            item.DownloadedBytes += bytesRead;
                            progress.Report(item);
                        }
                    }
                }

                item.Status = "Completed";
                progress.Report(item);
            }
            catch (OperationCanceledException)
            {
                item.Status = "Paused";
                progress.Report(item);
            }
            catch (Exception ex)
            {
                item.Status = "Error: " + ex.Message;
                progress.Report(item);
            }
        }
    }
}
