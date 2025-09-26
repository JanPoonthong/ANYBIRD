using UnityEngine;

namespace Assets.Scripts
{
    public enum GameDifficulty
    {
        Easy,
        Hard
    }

    public static class DifficultySettings
    {
        static GameDifficulty _current = GameDifficulty.Easy;

        public static void SetDifficulty(GameDifficulty difficulty)
        {
            _current = difficulty;
            Debug.Log($"Difficulty set to: {_current}");
        }

        public static GameDifficulty GetDifficulty()
        {
            return _current;
        }

        public static float GetPigHealth()
        {
            return _current == GameDifficulty.Easy ? 75f : 150f;
        }
    }
}
