using System;
using System.Collections.Generic;

namespace GameRatingSystem
{
    public interface IAccountService
    {
        void CreateAccount(GameAccount account);
        List<GameAccount> ReadAccounts();
        GameAccount ReadAccountById(int id);
        GameAccount FindAccount(string nameOrId);
        void RenameAccount(int id, string newName);
        void DeleteAccount(int id);
    }

    public interface IGameService
    {
        void CreateGame(int winnerId, int loserId, BaseGame game);
        List<BaseGame> ReadGames();
        List<BaseGame> ReadPlayerGamesByPlayerId(int playerId);
    }

    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;

        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public void CreateAccount(GameAccount account)
        {
            CheckName(account.UserName);
            _accountRepository.Create(account);
        }

        public List<GameAccount> ReadAccounts()
        {
            return _accountRepository.ReadAll();
        }

        public GameAccount ReadAccountById(int id)
        {
            return _accountRepository.ReadById(id);
        }

        public GameAccount FindAccount(string nameOrId)
        {
            if (int.TryParse(nameOrId, out int id))
                return _accountRepository.ReadById(id);
            else
                return _accountRepository.ReadByName(nameOrId);
        }

        public void RenameAccount(int id, string newName)
        {
            GameAccount account = _accountRepository.ReadById(id);
            CheckName(newName);

            account.UserName = newName;
            _accountRepository.Update(account);
        }

        public void DeleteAccount(int id)
        {
            _accountRepository.Delete(id);
        }

        private void CheckName(string userName)
        {
            foreach (GameAccount account in _accountRepository.ReadAll())
            {
                if (account.UserName == userName)
                    throw new ArgumentException($"Гравець з ім'ям {userName} вже існує.");
            }
        }
    }

    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;
        private readonly IAccountRepository _accountRepository;

        public GameService(IGameRepository gameRepository, IAccountRepository accountRepository)
        {
            _gameRepository = gameRepository;
            _accountRepository = accountRepository;
        }

        public void CreateGame(int winnerId, int loserId, BaseGame game)
        {
            if (winnerId == loserId)
                throw new ArgumentException("Гравець не може грати сам з собою.");

            GameAccount winner = _accountRepository.ReadById(winnerId);
            GameAccount loser = _accountRepository.ReadById(loserId);

            game.WinnerId = winner.Id;
            game.WinnerName = winner.UserName;
            game.WinnerRatingChange = winner.WinGame(game);

            game.LoserId = loser.Id;
            game.LoserName = loser.UserName;
            game.LoserRatingChange = loser.LoseGame(game);

            _accountRepository.Update(winner);
            _accountRepository.Update(loser);
            _gameRepository.Create(game);
        }

        public List<BaseGame> ReadGames()
        {
            return _gameRepository.ReadAll();
        }

        public List<BaseGame> ReadPlayerGamesByPlayerId(int playerId)
        {
            List<BaseGame> playerGames = new List<BaseGame>();

            foreach (BaseGame game in _gameRepository.ReadAll())
            {
                if (game.WinnerId == playerId || game.LoserId == playerId)
                    playerGames.Add(game);
            }

            return playerGames;
        }
    }
}
