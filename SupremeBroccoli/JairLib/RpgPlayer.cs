using JairLib.CombatSimulator;
using JairLib.QuestCore;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Graphics;
using System.Text.Json;

namespace JairLib
{
    public static class RpgPlayer
    {
        public static PlayerOverworld PlayerOverworld = new();
        public static PlayerCombatActor PlayerCombatActor = new()
        { // this needs to be in a json and needs to be loaded before the game starts, specifically for like new saves or first time playing or something.
            MaximumHealth = 20,
            CurrentHealth = 20,
            Name = "default",
            Speed = 10,
            Attack = 30,
            Moveset = [
                MoveList.Punch,
            ],
            Defense = 10,
            SpecialDefense = 10,
            Luck = 10,
            Accuracy = 10,
            Evasiveness = 10,
            identifier = "default",
            color = Color.White,
        };
        public static int PLAYER_TILESIZE_IN_WORLD = 100;
        public static List<Quest> IncompleteQuests = new(), CompleteQuests = new();
        public static Quest CurrentQuest = new();
        public static List<CombatActors> PlayerCurrentParty = new();
        public static List<CombatActors> PlayerReserveParty = new();

        public static void SetFirstQuestAsCurrent(string _jsonString, Texture2DAtlas _atlas)
        {
            CurrentQuest.QuestFileString = _jsonString;
            CurrentQuest.questAtlas = _atlas;
            using Stream stream = TitleContainer.OpenStream(CurrentQuest.QuestFileString);
            string jsonString = File.ReadAllText(CurrentQuest.QuestFileString);
            Quest deserializedJson = JsonSerializer.Deserialize<Quest>(jsonString);
            deserializedJson.QuestComplete = false;
            CurrentQuest = deserializedJson;
        }
    }
}
