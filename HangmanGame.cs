using System;
using System.Collections.Generic;
using System.Linq;

namespace wisielec
{
    public class HangmanGame
    {
        private static readonly Random _rng = new();
        private readonly HashSet<char> _correct = new();
        private readonly HashSet<char> _wrong = new();

        private static readonly string[] _words = new[]
        {
            "NIGER", "KEEP UP", "DISPATCH", "HUMUHUMUNUKUNUKUAPUA'A", "�YDZI",
            "WENEZUELA", "BUBA", "TITS", "ALKOHOL", "�ABKA" , "PIWO"
        };

        public string SecretWord { get; }
        public int WrongGuesses => _wrong.Count;
        public int MaxWrongGuesses { get; } = 6;
        public bool IsWon => SecretWord.All(c => c == ' ' || _correct.Contains(c));
        public bool IsLost => WrongGuesses >= MaxWrongGuesses;
        public bool IsGameOver => IsWon || IsLost;

        public string DisplayWord
        {
            get
            {
                return string.Join(" ", SecretWord.Select(c => c == ' ' ? "/" : (_correct.Contains(c) ? c.ToString() : "_")));
            }
        }

        public HangmanGame()
        {
            SecretWord = PickRandomWord().ToUpperInvariant();
        }

        private static string PickRandomWord()
        {
            return _words[_rng.Next(_words.Length)];
        }

        public bool Guess(char c)
        {
            if (IsGameOver) return false;

            c = char.ToUpperInvariant(c);
            if (SecretWord.Contains(c))
            {
                _correct.Add(c);
                return true;
            }

            _wrong.Add(c);
            return false;
        }
    }
}
