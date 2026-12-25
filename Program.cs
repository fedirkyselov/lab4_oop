using System;
using System.Collections.Generic;
using System.Text;

namespace GameRatingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            DbContext context = new DbContext();

            IAccountRepository accountRepository = new AccountRepository(context);
            IGameRepository gameRepository = new GameRepository(context);

            IAccountService accountService = new AccountService(accountRepository);
            IGameService gameService = new GameService(gameRepository, accountRepository);

            List<ICommand> commands = new List<ICommand>
            {
                new ShowPlayersCommand(accountService),
                new AddPlayerCommand(accountService),
                new PlayerStatsCommand(accountService, gameService),
                new PlayGameCommand(accountService, gameService),
                new ShowGamesCommand(gameService)
            };

            while (true)
            {
                Console.WriteLine("\nМеню:");
                for (int i = 0; i < commands.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {commands[i].GetDescription()}");
                }
                Console.WriteLine("0 - Вийти");

                Console.Write("Виберіть команду: ");
                string input = Console.ReadLine();

                if (input == "0")
                    break;

                if (!int.TryParse(input, out int number) || number < 1 || number > commands.Count)
                {
                    Console.WriteLine("Такої команди немає.");
                    continue;
                }

                Console.WriteLine();
                try
                {
                    commands[number - 1].Execute();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
            }
        }
    }
}