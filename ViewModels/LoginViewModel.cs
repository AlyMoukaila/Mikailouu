using Mikailouu.Services.Anime;
using Mikailouu.Services.Auth;

namespace Mikailouu.ViewModels;

internal sealed record LoginProviderCard(
    ILoginProvider.ProviderType Provider,
    string Name,
    string Description,
    string Initial);

internal sealed partial class LoginViewModel : ViewModelBase
{
    private readonly ILoginService _loginService;
    
    public IReadOnlyList<LoginProviderCard> LoginProviders { get; }

    private ILoginProvider? _currentProvider;

    [ObservableProperty] public partial bool IsLoading { get; set; }

    [ObservableProperty] public partial string StatusMessage { get; set; } = "";

    [ObservableProperty] public partial bool IsLoggedIn { get; set; }

    [ObservableProperty] public partial string Username { get; set; } = "";

    [ObservableProperty] public partial bool IsTokenInputVisible { get; set; }

    [ObservableProperty] public partial string Token { get; set; } = "";

    public event EventHandler? NavigateToMainRequested;

    private readonly IAnimeService _animeService;
    
    public LoginViewModel(ILoginService loginService, IAnimeService animeService)
    {
        _loginService = loginService;
        _animeService = animeService;
        LoginProviders =
        [
            new LoginProviderCard(ILoginProvider.ProviderType.Mal, "MyAnimeList", "Synchronisez votre liste et votre progression", "M"),
            new LoginProviderCard(ILoginProvider.ProviderType.AniList, "AniList", "Connectez-vous avec votre jeton AniList", "A")
        ];
    }

    public async Task CheckExistingLoginAsync()
    {
        IsLoading = true;
        StatusMessage = "Vérification de la connexion...";

        try
        {
            foreach (ILoginProvider provider in _loginService.Providers)
            {
                StatusMessage = $"Vérification de la connexion à {provider.Provider}...";
                string? username = await provider.CheckExistingLoginAsync().ConfigureAwait(true);
                
                if (username == null) continue;
                
                _currentProvider = provider;
                Username = username;
                IsLoggedIn = true;
                StatusMessage = $"Bienvenue, {username} (via {provider.Provider}) !";
                await ContinueAsync().ConfigureAwait(true);
                return;
            }

            IsLoggedIn = false;
            StatusMessage = "Veuillez vous connecter avec l’un des services disponibles.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task LoginAsync(ILoginProvider.ProviderType providerId)
    {
        ILoginProvider? provider = _loginService.GetProvider(providerId);
        if (provider == null)
        {
            StatusMessage = $"Erreur : fournisseur de connexion « {providerId} » inconnu.";
            return;
        }

        IsLoading = true;
        _currentProvider = provider;
        Progress<string> progress = new(message => StatusMessage = message);
        
        if (provider.Provider == ILoginProvider.ProviderType.AniList)
        {
            IsTokenInputVisible = true;
            StatusMessage = "Veuillez coller votre jeton AniList ci-dessous.";
            await provider.LoginAsync(progress).ConfigureAwait(true);
            IsLoading = false;
        }
        else
        {
            string? username = await provider.LoginAsync(progress).ConfigureAwait(true);

            if (username != null)
            {
                Username = username;
                IsLoggedIn = true;
                StatusMessage = $"Connexion réussie en tant que {username} (via {provider.Provider}) !";
                await ContinueAsync().ConfigureAwait(true);
            }
            else
            {
                IsLoading = false;
                StatusMessage = $"Échec de la connexion à {provider.Provider}. Veuillez réessayer.";
                _currentProvider = null;
            }
        }
    }

    [RelayCommand]
    private async Task SubmitToken()
    {
        if (_currentProvider == null || string.IsNullOrWhiteSpace(Token))
        {
            StatusMessage = "Veuillez saisir un jeton.";
            return;
        }

        IsLoading = true;
        await _currentProvider.SaveTokenAsync(Token).ConfigureAwait(true);
        
        string? username = await _currentProvider.CheckExistingLoginAsync().ConfigureAwait(true);
        if (username != null)
        {
            Username = username;
            IsLoggedIn = true;
            StatusMessage = $"Connexion réussie en tant que {username} (via {_currentProvider.Provider}) !";
            IsTokenInputVisible = false;
            await ContinueAsync().ConfigureAwait(true);
        }
        else
        {
            IsLoading = false;
            StatusMessage = "Jeton invalide. Veuillez réessayer.";
        }
    }

    [RelayCommand]
    private Task ContinueAsync()
    {
        if (_currentProvider != null)
        {
            NavigateToMainRequested?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            StatusMessage = "La session a expiré. Veuillez vous reconnecter.";
            IsLoggedIn = false;
        }

        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task ContinueWithoutLoggingIn()
    {
        await _animeService.SetActiveProviderAsync(ILoginProvider.ProviderType.Mal, null).ConfigureAwait(true);
        NavigateToMainRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Logout()
    {
        if (_currentProvider == null) return;
        
        _currentProvider.Logout();
        IsLoggedIn = false;
        IsTokenInputVisible = false;
        _currentProvider = null;
        StatusMessage = "Déconnecté. Vous pouvez vous reconnecter.";
    }
}