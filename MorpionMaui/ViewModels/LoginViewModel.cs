using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MorpionMaui.Services;

namespace MorpionMaui.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly ApiService _api;

    [ObservableProperty] private string email = "";
    [ObservableProperty] private string password = "";
    [ObservableProperty] private string errorMessage = "";
    [ObservableProperty] private bool isLoading = false;

    public LoginViewModel(ApiService api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task Login()
    {
        IsLoading = true;
        ErrorMessage = "";

        bool ok = await _api.LoginAsync(Email, Password);

        if (ok)
            await Shell.Current.GoToAsync("//MainPage");
        else
            ErrorMessage = "Email ou mot de passe incorrect";

        IsLoading = false;
    }

    [RelayCommand]
    private async Task Register()
    {
        IsLoading = true;
        ErrorMessage = "";

        bool ok = await _api.RegisterAsync(Email, Password);

        if (ok)
            ErrorMessage = "Compte créé ! Tu peux te connecter.";
        else
            ErrorMessage = "Erreur lors de l'inscription";

        IsLoading = false;
    }
}