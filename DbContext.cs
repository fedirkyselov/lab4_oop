using System.Collections.Generic;

namespace GameRatingSystem
{
    public class DbContext
    {
        public List<GameAccount> Accounts { get; } = new List<GameAccount>();
        public List<BaseGame> Games { get; } = new List<BaseGame>();

        public int NextAccountId { get; set; } = 1;
        public int NextGameId { get; set; } = 1;

        public DbContext()
        {
            AddStartAccounts();
            AddStartGames();
        }

        private void AddStartAccounts()
        {
            Accounts.Add(new StandardAccount("Василь", 150) { Id = 1 });
            Accounts.Add(new HalfLossAccount("Богдан", 85) { Id = 2 });
            Accounts.Add(new WinStreakAccount("Андрій", 100) { Id = 3 });

            NextAccountId = 4;
        }

        private void AddStartGames()
        {
            BaseGame game = GameFactory.CreateStandardGame(30);
            game.GameId = 1;
            game.WinnerId = 1;
            game.WinnerName = "Василь";
            game.WinnerRatingChange = 30;
            game.LoserId = 2;
            game.LoserName = "Богдан";
            game.LoserRatingChange = -15;
            Games.Add(game);

            NextGameId = 2;
        }
    }
}
