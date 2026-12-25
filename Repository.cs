using System;
using System.Collections.Generic;

namespace GameRatingSystem
{
    public interface IAccountRepository
    {
        void Create(GameAccount account);
        List<GameAccount> ReadAll();
        GameAccount ReadById(int id);
        GameAccount ReadByName(string name);
        void Update(GameAccount account);
        void Delete(int id);
    }

    public interface IGameRepository
    {
        void Create(BaseGame game);
        List<BaseGame> ReadAll();
        BaseGame ReadById(int id);
        void Update(BaseGame game);
        void Delete(int id);
    }

    public class AccountRepository : IAccountRepository
    {
        private readonly DbContext _context;

        public AccountRepository(DbContext context)
        {
            _context = context;
        }

        public void Create(GameAccount account)
        {
            account.Id = _context.NextAccountId;
            _context.NextAccountId++;

            _context.Accounts.Add(account);
        }

        public List<GameAccount> ReadAll()
        {
            return _context.Accounts;
        }

        public GameAccount ReadById(int id)
        {
            foreach (GameAccount account in _context.Accounts)
            {
                if (account.Id == id)
                    return account;
            }

            throw new ArgumentException($"Гравця з Id {id} не знайдено.");
        }

        public GameAccount ReadByName(string name)
        {
            foreach (GameAccount account in _context.Accounts)
            {
                if (account.UserName == name)
                    return account;
            }

            throw new ArgumentException($"Гравця з ім'ям {name} не знайдено.");
        }

        public void Update(GameAccount account)
        {
            GameAccount oldAccount = ReadById(account.Id);
            int index = _context.Accounts.IndexOf(oldAccount);

            _context.Accounts[index] = account;
        }

        public void Delete(int id)
        {
            GameAccount account = ReadById(id);
            _context.Accounts.Remove(account);
        }
    }

    public class GameRepository : IGameRepository
    {
        private readonly DbContext _context;

        public GameRepository(DbContext context)
        {
            _context = context;
        }

        public void Create(BaseGame game)
        {
            game.GameId = _context.NextGameId;
            _context.NextGameId++;

            _context.Games.Add(game);
        }

        public List<BaseGame> ReadAll()
        {
            return _context.Games;
        }

        public BaseGame ReadById(int id)
        {
            foreach (BaseGame game in _context.Games)
            {
                if (game.GameId == id)
                    return game;
            }

            throw new ArgumentException($"Гру з Id {id} не знайдено.");
        }

        public void Update(BaseGame game)
        {
            BaseGame oldGame = ReadById(game.GameId);
            int index = _context.Games.IndexOf(oldGame);

            _context.Games[index] = game;
        }

        public void Delete(int id)
        {
            BaseGame game = ReadById(id);
            _context.Games.Remove(game);
        }
    }
}
