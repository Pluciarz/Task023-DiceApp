using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using mobilna.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace mobilna.ViewModels
{
    [QueryProperty(nameof(DiceCount), "DiceCount")]
    [QueryProperty(nameof(ZeroToggle), "ZeroToggle")]
    public partial class ResultViewModel : ObservableObject
    {
        public string ResultString => $"Wylosowana wartość: {Result}";
        public string TimeString => $"Ostatnie losowanie: {Time}";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ResultString))]
        private int _result = 0;

        [ObservableProperty]
        private int _diceCount;

        [ObservableProperty]
        private bool _zeroToggle;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TimeString))]
        private string? _time;

        public ObservableCollection<Dice> Dices { get; } = new ObservableCollection<Dice>();

        [RelayCommand]
        private void ThrowDices()
        {
            Random random = new Random();
            Dices.Clear();
            int sum = 0;
            if (!ZeroToggle)
            {
                for (int i = 0; i < DiceCount; i++)
                {
                    int value = random.Next(1, 7);
                    sum += value;
                    Dices.Add(new Dice(value, $"kosc{value}.png"));
                }
            }
            else
            {
                for (int i = 0; i < DiceCount; i++)
                {
                    int value = random.Next(0, 7);
                    sum += value;
                    Dices.Add(new Dice(value, $"kosc{value}.png"));
                }
            }
            Result = sum;
            Time = DateTime.Now.ToString("HH:mm:ss.fff");
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
