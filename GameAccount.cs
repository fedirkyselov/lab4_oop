using System;

namespace GameRatingSystem
{
    public abstract class GameAccount
    {
        private string _userName = "";
        private int _currentRating;

        public int Id { get; set; }

        public string UserName
        {
            get => _userName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я користувача не може бути порожнім.");

                _userName = value;
            }
        }

        public int CurrentRating
        {
            get => _currentRating;
            private set
            {
                if (value < 1)
                    _currentRating = 1;
                else
                    _currentRating = value;
            }
        }

        public abstract string AccountType { get; }

        protected GameAccount(string userName, int initialRating = 100)
        {
            if (initialRating < 1)
                throw new ArgumentOutOfRangeException(nameof(initialRating), "Початковий рейтинг не може бути менше 1.");

            UserName = userName;
            CurrentRating = initialRating;
        }

        protected abstract int CalculateWinPoints(int gameRating);
        protected abstract int CalculateLosePoints(int gameRating);

        public int WinGame(BaseGame game)
        {
            int gameRating = game.GetRating(UserName);
            int points = CalculateWinPoints(gameRating);

            CurrentRating += points;

            return points;
        }

        public int LoseGame(BaseGame game)
        {
            int gameRating = game.GetRating(UserName);
            int points = CalculateLosePoints(gameRating);

            int oldRating = CurrentRating;
            CurrentRating -= points;

            return CurrentRating - oldRating;
        }
    }

    public class StandardAccount : GameAccount
    {
        public StandardAccount(string userName, int initialRating = 100) : base(userName, initialRating)
        {
        }

        public override string AccountType => "Стандартний";

        protected override int CalculateWinPoints(int gameRating)
        {
            return gameRating;
        }

        protected override int CalculateLosePoints(int gameRating)
        {
            return gameRating;
        }
    }

    public class HalfLossAccount : GameAccount
    {
        public HalfLossAccount(string userName, int initialRating = 100) : base(userName, initialRating)
        {
        }

        public override string AccountType => "Половина при програші";

        protected override int CalculateWinPoints(int gameRating)
        {
            return gameRating;
        }

        protected override int CalculateLosePoints(int gameRating)
        {
            return gameRating / 2;
        }
    }

    public class WinStreakAccount : GameAccount
    {
        private const int StreakBonus = 10;
        private int _winStreak = 0;

        public WinStreakAccount(string userName, int initialRating = 100) : base(userName, initialRating)
        {
        }

        public override string AccountType => "Бонус за серію";

        protected override int CalculateWinPoints(int gameRating)
        {
            if (gameRating == 0)
                return 0;

            _winStreak++;

            if (_winStreak >= 2)
                return gameRating + StreakBonus * (_winStreak - 1);
            else
                return gameRating;
        }

        protected override int CalculateLosePoints(int gameRating)
        {
            if (gameRating == 0)
                return 0;

            _winStreak = 0;
            return gameRating;
        }
    }
}
