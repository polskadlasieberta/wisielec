using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace wisielec
{
    public partial class MainWindow : Window
    {
        private HangmanGame _game;
        private readonly char[] _alphabet = "AĄBCĆDEĘFGHIJKLŁMNŃOÓPRSŚTUVWXYZŻŹ".ToCharArray();

        public MainWindow()
        {
            InitializeComponent();
            NewGameButton.Click += NewGameButton_Click;
            RevealButton.Click += RevealButton_Click;
            InitializeLettersPanel();
            StartNewGame();
        }

        private void InitializeLettersPanel()
        {
            LettersPanel.Children.Clear();
            foreach (var c in _alphabet)
            {
                var btn = new Button
                {
                    Content = c.ToString(),
                    Width = 40,
                    Height = 40,
                    Margin = new Thickness(2)
                };
                btn.Click += LetterButton_Click;
                LettersPanel.Children.Add(btn);
            }
        }

        private void StartNewGame()
        {
            _game = new HangmanGame();
            UpdateUi();
            EnableAllLetterButtons(true);
            ClearCanvas();
            DrawHangman(0);
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }

        private void RevealButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Słowo: {_game.SecretWord}", "Pokaż słowo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void LetterButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Content is string s && s.Length == 1)
            {
                btn.IsEnabled = false;
                var ch = char.ToUpperInvariant(s[0]);
                var result = _game.Guess(ch);
                UpdateUi();
                DrawHangman(_game.WrongGuesses);

                if (_game.IsWon)
                {
                    EnableAllLetterButtons(false);
                    MessageBox.Show("Gratulacje! Wygrałeś!", "Koniec gry", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if (_game.IsLost)
                {
                    EnableAllLetterButtons(false);
                    MessageBox.Show($"Przegrałeś. Słowo to: {_game.SecretWord}", "Koniec gry", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
        }

        private void UpdateUi()
        {
            WordTextBlock.Text = _game.DisplayWord;
            AttemptsTextBlock.Text = $"Błędne zgadywania: {_game.WrongGuesses}/{_game.MaxWrongGuesses}";
            StatusTextBlock.Text = _game.IsGameOver
                ? (_game.IsWon ? "Wygrałeś" : "Przegrałeś")
                : "Powodzenia!";
        }

        private void EnableAllLetterButtons(bool enabled)
        {
            foreach (var child in LettersPanel.Children.OfType<Button>())
                child.IsEnabled = enabled;
        }

        private void ClearCanvas()
        {
            HangmanCanvas.Children.Clear();
        }

        private void DrawHangman(int wrong)
        {

            DrawGallows();

            if (wrong >= 1) DrawHead();
            if (wrong >= 2) DrawBody();
            if (wrong >= 3) DrawLeftArm();
            if (wrong >= 4) DrawRightArm();
            if (wrong >= 5) DrawLeftLeg();
            if (wrong >= 6) DrawRightLeg();
        }

        private void DrawGallows()
        {
            var stroke = Brushes.SaddleBrown;
            var thickness = 6.0;

            var baseLine = new Line { X1 = 30, Y1 = 340, X2 = 170, Y2 = 340, Stroke = stroke, StrokeThickness = thickness };
            HangmanCanvas.Children.Add(baseLine);

            var pole = new Line { X1 = 80, Y1 = 340, X2 = 80, Y2 = 40, Stroke = stroke, StrokeThickness = thickness };
            HangmanCanvas.Children.Add(pole);

            var beam = new Line { X1 = 80, Y1 = 40, X2 = 220, Y2 = 40, Stroke = stroke, StrokeThickness = thickness };
            HangmanCanvas.Children.Add(beam);

            var rope = new Line { X1 = 220, Y1 = 40, X2 = 220, Y2 = 100, Stroke = Brushes.Black, StrokeThickness = 3 };
            HangmanCanvas.Children.Add(rope);
        }

        private void DrawHead()
        {
            var head = new Ellipse
            {
                Width = 50,
                Height = 50,
                Stroke = Brushes.Black,
                StrokeThickness = 3
            };
            Canvas.SetLeft(head, 195);
            Canvas.SetTop(head, 100);
            HangmanCanvas.Children.Add(head);
        }

        private void DrawBody()
        {
            var body = new Line { X1 = 220, Y1 = 150, X2 = 220, Y2 = 230, Stroke = Brushes.Black, StrokeThickness = 3 };
            HangmanCanvas.Children.Add(body);
        }

        private void DrawLeftArm()
        {
            var arm = new Line { X1 = 220, Y1 = 170, X2 = 190, Y2 = 200, Stroke = Brushes.Black, StrokeThickness = 3 };
            HangmanCanvas.Children.Add(arm);
        }

        private void DrawRightArm()
        {
            var arm = new Line { X1 = 220, Y1 = 170, X2 = 250, Y2 = 200, Stroke = Brushes.Black, StrokeThickness = 3 };
            HangmanCanvas.Children.Add(arm);
        }

        private void DrawLeftLeg()
        {
            var leg = new Line { X1 = 220, Y1 = 230, X2 = 190, Y2 = 280, Stroke = Brushes.Black, StrokeThickness = 3 };
            HangmanCanvas.Children.Add(leg);
        }

        private void DrawRightLeg()
        {
            var leg = new Line { X1 = 220, Y1 = 230, X2 = 250, Y2 = 280, Stroke = Brushes.Black, StrokeThickness = 3 };
            HangmanCanvas.Children.Add(leg);
        }
    }
}
