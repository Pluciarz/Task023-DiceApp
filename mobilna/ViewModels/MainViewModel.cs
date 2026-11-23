using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using mobilna.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace mobilna.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _diceCount = 1;

        [ObservableProperty]
        private bool _zeroToggle = false;

        [RelayCommand]
        private async Task ThrowDices()
        {
            await Shell.Current.GoToAsync(nameof(ResultPage), new Dictionary<string, object>
            {
                { "DiceCount", DiceCount },
                { "ZeroToggle", ZeroToggle }
            });
        }
    }
}
