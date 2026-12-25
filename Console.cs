using System;
using System.Collections.Generic;

namespace GameRatingSystem
{
    public interface ICommand
    {
        string GetDescription();
        void Execute();
    }

    public class ShowPlayersCommand : ICommand
    {
        private readonly IAccountService _accountService;

        public ShowPlayersCommand(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public string GetDescription()
        {
            return "Показати всіх гравців";
        }

        public void Execute()
        {
            List<GameAccount> accounts = _accountService.ReadAccounts();

            if (accounts.Count == 0)
            {
                Console.WriteLine("Гравців ще немає.");
                return;
            }

            foreach (GameAccount account in accounts)
            {
                Console.WriteLine($"ID: {account.Id} | {account.UserName} | {account.AccountType} | Рейтинг: {account.CurrentRating}");
            }
        }
    }

    public class AddPlayerCommand : ICommand
    {
        private readonly IAccountService _accountService;

        public AddPlayerCommand(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public string GetDescription()
        {
            return "Додати нового гравця";
        }

        public void Execute()
        {
            Console.Write("Ім'я гравця: ");
            string name = Console.ReadLine().Trim();

            Console.WriteLine("1 Стандартний");
            Console.WriteLine("2 Половина при програші");
            Console.WriteLine("3 Бонус за серію");
            Console.Write("Тип акаунту: ");
            int type = int.Parse(Console.ReadLine());

            Console.Write("Початковий рейтинг: ");
            int rating = int.Parse(Console.ReadLine());

            GameAccount account;
            if (type == 1)
                account = new StandardAccount(name, rating);
            else if (type == 2)
                account = new HalfLossAccount(name, rating);
            else if (type == 3)
                account = new WinStreakAccount(name, rating);
            else
                throw new ArgumentException("Такого типу акаунту немає.");

            _accountService.CreateAccount(account);
            Console.WriteLine($"Гравця {account.UserName} додано (ID: {account.Id}).");
        }
    }

    public class PlayerStatsCommand : ICommand
    {
        private readonly IAccountService _accountService;
        private readonly IGameService _gameService;

        public PlayerStatsCommand(IAccountService accountService, IGameService gameService)
        {
            _accountService = accountService;
            _gameService = gameService;
        }

        public string GetDescription()
        {
            return "Показати статистику та ігри гравця";
        }

        public void Execute()
        {
            Console.Write("Ім'я або ID гравця: ");
            string nameOrId = Console.ReadLine().Trim();

            GameAccount account = _accountService.FindAccount(nameOrId);
            List<BaseGame> games = _gameService.ReadPlayerGamesByPlayerId(account.Id);

            Console.WriteLine($"Статистика: {account.UserName} ({account.AccountType}), рейтинг: {account.CurrentRating}, ігор: {games.Count}");

            if (games.Count == 0)
            {
                Console.WriteLine("Ігор ще немає.");
                return;
            }

            foreach (BaseGame game in games)
            {
                if (game.WinnerId == account.Id)
                    Console.WriteLine($"  #{game.GameId} | {game.GameType} | vs {game.LoserName} | Перемога (+{game.WinnerRatingChange})");
                else
                    Console.WriteLine($"  #{game.GameId} | {game.GameType} | vs {game.WinnerName} | Поразка ({game.LoserRatingChange})");
            }
        }
    }

    public class PlayGameCommand : ICommand
    {
        private readonly IAccountService _accountService;
        private readonly IGameService _gameService;

        public PlayGameCommand(IAccountService accountService, IGameService gameService)
        {
            _accountService = accountService;
            _gameService = gameService;
        }

        public string GetDescription()
        {
            return "Зіграти гру";
        }

        public void Execute()
        {
            Console.Write("Ім'я або ID переможця: ");
            GameAccount winner = _accountService.FindAccount(Console.ReadLine().Trim());

            Console.Write("Ім'я або ID того, хто програв: ");
            GameAccount loser = _accountService.FindAccount(Console.ReadLine().Trim());

            Console.WriteLine("1 Стандартна");
            Console.WriteLine("2 Тренувальна (без рейтингу)");
            Console.WriteLine("3 Один на рейтинг");
            Console.Write("Тип гри: ");
            int type = int.Parse(Console.ReadLine());

            BaseGame game;
            if (type == 1)
            {
                Console.Write("Рейтинг гри: ");
                int rating = int.Parse(Console.ReadLine());
                game = GameFactory.CreateStandardGame(rating);
            }
            else if (type == 2)
            {
                game = GameFactory.CreateTrainingGame();
            }
            else if (type == 3)
            {
                Console.Write("Рейтинг гри: ");
                int rating = int.Parse(Console.ReadLine());

                Console.WriteLine($"Хто грає на рейтинг? 1 - {winner.UserName}, 2 - {loser.UserName}");
                int player = int.Parse(Console.ReadLine());

                if (player == 1)
                    game = GameFactory.CreateOnePlayerRatingGame(rating, winner.UserName);
                else if (player == 2)
                    game = GameFactory.CreateOnePlayerRatingGame(rating, loser.UserName);
                else
                    throw new ArgumentException("Треба вибрати 1 або 2.");
            }
            else
            {
                throw new ArgumentException("Такого типу гри немає.");
            }

            _gameService.CreateGame(winner.Id, loser.Id, game);

            Console.WriteLine($"Гра #{game.GameId} ({game.GameType}): {winner.UserName} переміг {loser.UserName}.");
            Console.WriteLine($"{winner.UserName}: +{game.WinnerRatingChange}, рейтинг: {winner.CurrentRating}");
            Console.WriteLine($"{loser.UserName}: {game.LoserRatingChange}, рейтинг: {loser.CurrentRating}");
        }
    }

    public class ShowGamesCommand : ICommand
    {
        private readonly IGameService _gameService;

        public ShowGamesCommand(IGameService gameService)
        {
            _gameService = gameService;
        }

        public string GetDescription()
        {
            return "Показати всі ігри";
        }

        public void Execute()
        {
            List<BaseGame> games = _gameService.ReadGames();

            if (games.Count == 0)
            {
                Console.WriteLine("Ігор ще немає.");
                return;
            }

            foreach (BaseGame game in games)
            {
                Console.WriteLine($"Гра #{game.GameId} [{game.GameType}]: {game.WinnerName} (+{game.WinnerRatingChange}) переміг {game.LoserName} ({game.LoserRatingChange})");
            }
        }
    }
}