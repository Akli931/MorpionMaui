using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MorpionMaui.Models;
using MorpionMaui.Services;

namespace MorpionMaui.ViewModels
{
    public partial class GameViewModel : ObservableObject
    {
        private readonly GameBoard _board = new();
        private readonly FakeGameHistory _history = FakeGameHistory.Instance;
        private readonly ApiService _api = new();

        private bool _isVsBot = false;
        private Guid? _gameId = null;

        [ObservableProperty] private bool modeVisible = true;
        [ObservableProperty] private bool jeuVisible = false;
        [ObservableProperty] private string statusText = "Choisis ton mode de jeu";
        [ObservableProperty] private string cell00 = "";
        [ObservableProperty] private string cell01 = "";
        [ObservableProperty] private string cell02 = "";
        [ObservableProperty] private string cell10 = "";
        [ObservableProperty] private string cell11 = "";
        [ObservableProperty] private string cell12 = "";
        [ObservableProperty] private string cell20 = "";
        [ObservableProperty] private string cell21 = "";
        [ObservableProperty] private string cell22 = "";
        [ObservableProperty] private int victoires;
        [ObservableProperty] private int defaites;
        [ObservableProperty] private int nuls;

        public GameViewModel()
        {
            Victoires = _history.Victoires;
            Defaites = _history.Defaites;
            Nuls = _history.Nuls;
        }

        [RelayCommand]
        private async Task ChoisirMode(string param)
        {
            _isVsBot = param == "bot";

            if (_isVsBot)
            {
                StatusText = "Connexion à l'API...";
                _gameId = await _api.CreateGameAsync();

                if (_gameId == null)
                {
                    StatusText = "Erreur : impossible de contacter l'API";
                    return;
                }
            }

            ModeVisible = false;
            JeuVisible = true;
            StatusText = "Tour du joueur X";
        }

        [RelayCommand]
        private void NouvellePartie()
        {
            _board.Reset();
            _gameId = null;
            ModeVisible = true;
            JeuVisible = false;
            StatusText = "Choisis ton mode de jeu";

            Cell00 = ""; Cell01 = ""; Cell02 = "";
            Cell10 = ""; Cell11 = ""; Cell12 = "";
            Cell20 = ""; Cell21 = ""; Cell22 = "";
        }

        [RelayCommand]
        private async Task Play(string param)
        {
            var parts = param.Split(',');
            int row = int.Parse(parts[0]);
            int col = int.Parse(parts[1]);

            if (_isVsBot)
            {
                await PlayVsApi(row, col);
            }
            else
            {
                PlayLocal(row, col);
            }
        }

        // Mode local (Humain vs Humain) — inchangé
        private void PlayLocal(int row, int col)
        {
            bool valide = _board.Play(row, col);
            if (!valide) return;

            SetCell(row, col, _board.GetCell(row, col).ToString());

            if (_board.IsGameOver)
            {
                HandleEndGameLocal();
                return;
            }

            StatusText = $"Tour du joueur {_board.CurrentPlayer}";
        }

        // Mode API (Humain vs Bot)
        private async Task PlayVsApi(int row, int col)
        {
            if (_gameId == null) return;

            // Convertir (row, col) en position 0-8
            int position = row * 3 + col;

            StatusText = "En attente de l'API...";
            var state = await _api.PlayMoveAsync(_gameId.Value, position);

            if (state == null)
            {
                StatusText = "Erreur lors du coup";
                return;
            }

            // Mettre à jour tout le plateau depuis la réponse de l'API
            UpdateBoardFromApi(state.Board);

            if (state.Status == "Finished")
            {
                HandleEndGameApi(state.Winner);
                return;
            }

            StatusText = "Tour du joueur X";
        }

        private void UpdateBoardFromApi(string?[] board)
        {
            // L'API renvoie un tableau de 9 cases (0-8)
            Cell00 = board[0] ?? "";
            Cell01 = board[1] ?? "";
            Cell02 = board[2] ?? "";
            Cell10 = board[3] ?? "";
            Cell11 = board[4] ?? "";
            Cell12 = board[5] ?? "";
            Cell20 = board[6] ?? "";
            Cell21 = board[7] ?? "";
            Cell22 = board[8] ?? "";
        }

        private void HandleEndGameLocal()
        {
            if (_board.Winner.HasValue)
                StatusText = $"Joueur {_board.Winner.Value} a gagné !";
            else
                StatusText = "Match nul !";
        }

        private void HandleEndGameApi(string? winner)
        {
            if (winner == "X")
            {
                StatusText = "Tu as gagné !";
                _history.AjouterPartie("Victoire");
            }
            else if (winner == "O")
            {
                StatusText = "Le bot a gagné !";
                _history.AjouterPartie("Défaite");
            }
            else
            {
                StatusText = "Match nul !";
                _history.AjouterPartie("Nul");
            }

            Victoires = _history.Victoires;
            Defaites = _history.Defaites;
            Nuls = _history.Nuls;
        }

        private void SetCell(int row, int col, string valeur)
        {
            switch (row, col)
            {
                case (0, 0): Cell00 = valeur; break;
                case (0, 1): Cell01 = valeur; break;
                case (0, 2): Cell02 = valeur; break;
                case (1, 0): Cell10 = valeur; break;
                case (1, 1): Cell11 = valeur; break;
                case (1, 2): Cell12 = valeur; break;
                case (2, 0): Cell20 = valeur; break;
                case (2, 1): Cell21 = valeur; break;
                case (2, 2): Cell22 = valeur; break;
            }
        }
    }
}