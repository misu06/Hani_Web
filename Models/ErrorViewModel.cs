using MovieExplorer.Models;
using MovieExplorer.Services;

namespace MovieExplorer.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}


