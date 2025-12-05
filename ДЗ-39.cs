using System;
using System.Collections.Generic;

public class Player
{

    private int _id;
    private string _nickname;
    private int _level;
    private bool _isBanned;

    private static int s_nextId = 1;

    public Player(string nickname, int level)
    {
        _id = s_nextId++;
        _nickname = nickname;
        _level = level;
        _isBanned = false;
    }

    public Player(int id, string nickname, int level, bool isBanned)
    {
        _id = id;
        _nickname = nickname;
        _level = level;
        _isBanned = isBanned;
    }

    public int Id
    {
        get { return _id; }
    }

    public string Nickname
    {
        get { return _nickname; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _nickname = value;
        }
    }

    public int Level
    {
        get { return _level; }
        set
        {
            if (value >= 0)
                _level = value;
        }
    }

    public bool IsBanned
    {
        get { return _isBanned; }
        set { _isBanned = value; }
    }

    public void DisplayInfo()
    {
        string status = _isBanned ? "ЗАБАНЕН" : "АКТИВЕН";
        Console.ForegroundColor = _isBanned ? ConsoleColor.Red : ConsoleColor.Green;
        Console.WriteLine($"ID: {_id} | Ник: {_nickname} | Уровень: {_level} | Статус: {status}");
        Console.ResetColor();
    }

    public void LevelUp()
    {
        _level++;
        Console.WriteLine($"Игрок {_nickname} повысил уровень до {_level}!");
    }

    public static void ResetIdCounter()
    {
        s_nextId = 1;
    }
}

public class PlayerDatabase
{

    private Dictionary<int, Player> _players;
    private int _totalBannedPlayers;

    public PlayerDatabase()
    {
        _players = new Dictionary<int, Player>();
        _totalBannedPlayers = 0;
    }

    public int TotalPlayers
    {
        get { return _players.Count; }
    }

    public int TotalBannedPlayers
    {
        get { return _totalBannedPlayers; }
    }

    public bool AddPlayer(string nickname, int level)
    {
        if (string.IsNullOrWhiteSpace(nickname))
        {
            Console.WriteLine("Ошибка: никнейм не может быть пустым!");
            return false;
        }

        if (level < 0)
        {
            Console.WriteLine("Ошибка: уровень не может быть отрицательным!");
            return false;
        }

        Player newPlayer = new Player(nickname, level);
        _players.Add(newPlayer.Id, newPlayer);

        Console.WriteLine($"Игрок '{nickname}' добавлен с ID: {newPlayer.Id}");
        return true;
    }

    private Player FindPlayerById(int id)
    {
        if (_players.ContainsKey(id))
        {
            return _players[id];
        }
        return null;
    }

    public bool BanPlayer(int id)
    {
        Player player = FindPlayerById(id);

        if (player == null)
        {
            Console.WriteLine($"Ошибка: игрок с ID {id} не найден!");
            return false;
        }

        if (player.IsBanned)
        {
            Console.WriteLine($"Игрок с ID {id} уже забанен!");
            return false;
        }

        player.IsBanned = true;
        _totalBannedPlayers++;

        Console.WriteLine($"Игрок '{player.Nickname}' (ID: {id}) забанен!");
        return true;
    }

    public bool UnbanPlayer(int id)
    {
        Player player = FindPlayerById(id);

        if (player == null)
        {
            Console.WriteLine($"Ошибка: игрок с ID {id} не найден!");
            return false;
        }

        if (!player.IsBanned)
        {
            Console.WriteLine($"Игрок с ID {id} не забанен!");
            return false;
        }

        player.IsBanned = false;
        _totalBannedPlayers--;

        Console.WriteLine($"Игрок '{player.Nickname}' (ID: {id}) разбанен!");
        return true;
    }

    public bool DeletePlayer(int id)
    {
        Player player = FindPlayerById(id);

        if (player == null)
        {
            Console.WriteLine($"Ошибка: игрок с ID {id} не найден!");
            return false;
        }

        if (player.IsBanned)
        {
            _totalBannedPlayers--;
        }

        string nickname = player.Nickname;
        _players.Remove(id);

        Console.WriteLine($"Игрок '{nickname}' (ID: {id}) удален из базы данных!");
        return true;
    }

    public void DisplayAllPlayers()
    {
        if (_players.Count == 0)
        {
            Console.WriteLine("В базе данных нет игроков!");
            return;
        }

        Console.WriteLine("=== ВСЕ ИГРОКИ В БАЗЕ ДАННЫХ ===");
        foreach (var player in _players.Values)
        {
            player.DisplayInfo();
        }
        Console.WriteLine($"Всего игроков: {_players.Count} | Забанено: {_totalBannedPlayers}");
    }

    public void DisplayActivePlayers()
    {
        bool found = false;

        Console.WriteLine("=== АКТИВНЫЕ ИГРОКИ ===");
        foreach (var player in _players.Values)
        {
            if (!player.IsBanned)
            {
                player.DisplayInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Нет активных игроков!");
        }
    }

    public void DisplayBannedPlayers()
    {
        bool found = false;

        Console.WriteLine("=== ЗАБАНЕННЫЕ ИГРОКИ ===");
        foreach (var player in _players.Values)
        {
            if (player.IsBanned)
            {
                player.DisplayInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Нет забаненных игроков!");
        }
    }

    public void FindPlayerByNickname(string nickname)
    {
        bool found = false;

        Console.WriteLine($"=== РЕЗУЛЬТАТЫ ПОИСКА ПО НИКНЕЙМУ: '{nickname}' ===");
        foreach (var player in _players.Values)
        {
            if (player.Nickname.IndexOf(nickname, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                player.DisplayInfo();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine($"Игроки с никнеймом '{nickname}' не найдены!");
        }
    }

    public void DisplayStatistics()
    {
        int activePlayers = _players.Count - _totalBannedPlayers;

        Console.WriteLine("=== СТАТИСТИКА БАЗЫ ДАННЫХ ===");
        Console.WriteLine($"Всего игроков: {_players.Count}");
        Console.WriteLine($"Активных игроков: {activePlayers}");
        Console.WriteLine($"Забаненных игроков: {_totalBannedPlayers}");

        if (_players.Count > 0)
        {
            double banPercentage = (_totalBannedPlayers * 100.0) / _players.Count;
            Console.WriteLine($"Процент забаненных: {banPercentage:F1}%");
        }
    }
}

class Program
{
    
    private const string AddPlayerOption = "1";
    private const string BanPlayerOption = "2";
    private const string UnbanPlayerOption = "3";
    private const string DeletePlayerOption = "4";
    private const string DisplayAllOption = "5";
    private const string DisplayActiveOption = "6";
    private const string DisplayBannedOption = "7";
    private const string FindPlayerOption = "8";
    private const string StatisticsOption = "9";
    private const string ExitOption = "0";

    static void Main()
    {
        PlayerDatabase database = new PlayerDatabase();
        bool isRunning = true;

        Console.Title = "База данных игроков";
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== БАЗА ДАННЫХ ИГРОКОВ ===");
        Console.ResetColor();

        database.AddPlayer("Макс123", 15);
        database.AddPlayer("Тима", 22);
        database.AddPlayer("Марго", 8);
        database.AddPlayer("Мастер_Dru", 30);

        while (isRunning)
        {
            DisplayMenu();

            Console.Write("\nВыберите действие: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case AddPlayerOption:
                    AddPlayerMenu(database);
                    break;

                case BanPlayerOption:
                    BanPlayerMenu(database);
                    break;

                case UnbanPlayerOption:
                    UnbanPlayerMenu(database);
                    break;

                case DeletePlayerOption:
                    DeletePlayerMenu(database);
                    break;

                case DisplayAllOption:
                    database.DisplayAllPlayers();
                    break;

                case DisplayActiveOption:
                    database.DisplayActivePlayers();
                    break;

                case DisplayBannedOption:
                    database.DisplayBannedPlayers();
                    break;

                case FindPlayerOption:
                    FindPlayerMenu(database);
                    break;

                case StatisticsOption:
                    database.DisplayStatistics();
                    break;

                case ExitOption:
                    isRunning = false;
                    Console.WriteLine("Выход из программы. До свидания!");
                    break;

                default:
                    Console.WriteLine("Неверный выбор! Попробуйте снова.");
                    break;
            }

            if (isRunning)
            {
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
        Console.WriteLine($"{AddPlayerOption}. Добавить игрока");
        Console.WriteLine($"{BanPlayerOption}. Забанить игрока");
        Console.WriteLine($"{UnbanPlayerOption}. Разбанить игрока");
        Console.WriteLine($"{DeletePlayerOption}. Удалить игрока");
        Console.WriteLine($"{DisplayAllOption}. Показать всех игроков");
        Console.WriteLine($"{DisplayActiveOption}. Показать активных игроков");
        Console.WriteLine($"{DisplayBannedOption}. Показать забаненных игроков");
        Console.WriteLine($"{FindPlayerOption}. Найти игрока по никнейму");
        Console.WriteLine($"{StatisticsOption}. Статистика базы данных");
        Console.WriteLine($"{ExitOption}. Выход");
    }

    private static void AddPlayerMenu(PlayerDatabase database)
    {
        Console.WriteLine("\n=== ДОБАВЛЕНИЕ ИГРОКА ===");

        Console.Write("Введите никнейм: ");
        string nickname = Console.ReadLine();

        Console.Write("Введите уровень: ");
        if (int.TryParse(Console.ReadLine(), out int level))
        {
            database.AddPlayer(nickname, level);
        }
        else
        {
            Console.WriteLine("Ошибка: некорректный уровень!");
        }
    }

    private static void BanPlayerMenu(PlayerDatabase database)
    {
        Console.WriteLine("\n=== БАН ИГРОКА ===");

        Console.Write("Введите ID игрока для бана: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            database.BanPlayer(id);
        }
        else
        {
            Console.WriteLine("Ошибка: некорректный ID!");
        }
    }

    private static void UnbanPlayerMenu(PlayerDatabase database)
    {
        Console.WriteLine("\n=== РАЗБАН ИГРОКА ===");

        Console.Write("Введите ID игрока для разбана: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            database.UnbanPlayer(id);
        }
        else
        {
            Console.WriteLine("Ошибка: некорректный ID!");
        }
    }

    private static void DeletePlayerMenu(PlayerDatabase database)
    {
        Console.WriteLine("\n=== УДАЛЕНИЕ ИГРОКА ===");

        Console.Write("Введите ID игрока для удаления: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            database.DeletePlayer(id);
        }
        else
        {
            Console.WriteLine("Ошибка: некорректный ID!");
        }
    }

    private static void FindPlayerMenu(PlayerDatabase database)
    {
        Console.WriteLine("\n=== ПОИСК ИГРОКА ===");

        Console.Write("Введите никнейм или его часть: ");
        string nickname = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nickname))
        {
            database.FindPlayerByNickname(nickname);
        }
        else
        {
            Console.WriteLine("Ошибка: никнейм не может быть пустым!");
        }
    }
}