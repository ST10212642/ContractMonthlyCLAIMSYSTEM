using System.Collections.ObjectModel;
using Core.Models;

namespace WPFApp.ViewModels
{
    public class MainWindowViewModel
    {
        public ObservableCollection<Claim> Claims { get; set; } = new ObservableCollection<Claim>
        {
            // Mock data for prototype
            new Claim { ClaimId = 1, TotalAmount = 1200, Status = "Pending", Description = "AI Lectures" }
        };
        // Add commands as placeholders if using MVVM toolkit
    }
}
