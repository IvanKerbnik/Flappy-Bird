using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using Flappy_Bird.Models;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Игровой движок: физика, трубы, очки.
    /// </summary>
    public class GameEngine
    {
        /// <summary>Птица игрока.</summary>
        public Bird Player { get; private set; }

        /// <summary>Список труб.</summary>
        public List<Pipe> Pipes { get; private set; }

        /// <summary>Список монет.</summary>
        public List<Coin> Coins { get; private set; }

        /// <summary>Счет.</summary>
        public int Score { get; private set; }

        /// <summary>Уровень 1-3.</summary>
        public int Level { get; set; } = 1;

        /// <summary>Игра окончена.</summary>
        public bool IsGameOver { get; private set; }

        /// <summary>Смещение для параллакса.</summary>
        public float ParallaxOffset { get; private set; }

        private const float BaseGravity = 900f;
        private const float PipeSpeed = 200f;
        private float _spawnTimer = 0f;
        private readonly Random _rnd = new Random();
        private readonly GameSaveData _save;

        /// <summary>Событие прыжка.</summary>
        public event Action OnFlap;

        /// <summary>Событие очка.</summary>
        public event Action OnScore;

        /// <summary>Событие удара.</summary>
        public event Action OnHit;

        /// <summary>
        /// Конструктор движка.
        /// </summary>
        public GameEngine(GameSaveData saveData)
        {
            _save = saveData;
            ResetGame();
        }

        /// <summary>
        /// Сброс игры.
        /// </summary>
        public void ResetGame()
        {
            Player = new Bird { X = 120, Y = 300 };
            Pipes = new List<Pipe>();
            Coins = new List<Coin>();
            Score = 0;
            IsGameOver = false;
            _spawnTimer = 0;
        }

        /// <summary>
        /// Обновление логики.
        /// </summary>
        public void Update (float deltaTime, int width, int height)
        {
            if (IsGameOver)
                return;

            ParallaxOffset += PipeSpeed * deltaTime * 0.5f;

            float gravity = BaseGravity * _save.GravityMultiplier * (Level == 3 ? 1.2f : 1f);
            Player.VelocityY += gravity * deltaTime;
            Player.Y += Player.VelocityY * deltaTime;

            if (Player.Y < 0)
            {
                Player.Y = 0;
                Player.VelocityY = 0;
            }

            if (Player.Y > height)
            {
                TriggerGameOver();
                return;
            }

            Player.Angle = Math.Max(-30f, Math.Min(90f, Player.VelocityY * 0.1f));

            if (Player.HasShied)
            {
                Player.ShiedTimer -= deltaTime;
                if (Player.ShiedTimer <=0)
                    Player.HasShied = false;
            }

            _spawnTimer += deltaTime;
            if(_spawnTimer > 1.6f)
            {
                _spawnTimer = 0;
                SpawnPipe(width, height);
            }

            float speed = PipeSpeed * (Level == 3 ? 1.3f : 1f);

            for (int i = Pipes.Count -1; i >= 0; i--)
            {
                var pipe = Pipes[i];
                pipe.X -= speed * deltaTime;

                if (Level == 2)
                    pipe.GapY += (float)Math.Sin(pipe.X * 0.01f) * 50f * deltaTime;

                if (!pipe.Passed && pipe.X + pipe.Width < Player.X)
                {
                    pipe.Passed = true;
                    Score++;
                    OnScore?.Invoke();
                    if (Score > _save.HighScore)
                        _save.HighScore = Score;
                }

                if (CheckPipeCollision(pipe))
                {
                    if (Player.HasShied)
                    {
                        Player.HasShied = false;
                        Pipes.RemoveAt(i);
                        continue;
                    }
                    TriggerGameOver();
                    return;
                }

                if (pipe.X + pipe.Width<0)
                    Pipes.RemoveAt(i);
            }

            for (int i = Coins.Count -1; i >= 0;i--)
            {
                var c = Coins[i];
                c.X -= speed * deltaTime;

                if (CheckCircleCollision(Player.X, Player.Y, Player.Radius, c.X , c.Y, c.Rarius))
                {
                    if (c.IsShied)
                    {
                        Player.HasShied = true;
                        Player.ShiedTimer = 5f;
                    }
                    else
                    {
                        Score += 5;
                    }

                    OnScore?.Invoke();
                    Coins.RemoveAt(i);
                }
                else if (c.X < -20)
                {
                    Coins.RemoveAt(i);
                }
            }
        }

        private void SpawnPipe(int width, int height)
        {
            float gap = _save.PipeGap * (Level == 3 ? 0.7f : 1f);
            float minGapY = 120f;
            float maxGapY = height - gap - 120f;
            float gapY = (float)(_rnd.NextDouble() * (maxGapY- minGapY) + minGapY);

            Pipes.Add(new Pipe { X = width + 100, GapY = gapY , GapHeight = gap});

            if (_rnd.Next(0,100) < 40)
            {
                Coins.Add(new Coin
                {
                    X = width + 130,
                    Y = gapY + gap / 2,
                    IsShied = _rnd.Next(0, 100) < 10
                });
            }
        }

        private bool CheckPipeCollision(Pipe pipe)
        {
            Rectangle birdRect = new Rectangle(
                (int)(Player.X - Player.Radius),
                (int)(Player.Y - Player.Radius),
                (int)(Player.Radius * 2),
                (int)(Player.Radius * 2));

            Rectangle top = new Rectangle(
                (int)pipe.X,
                0,
                (int)pipe.Width,
                (int)pipe.GapY);

            Rectangle bottom = new Rectangle(
                (int)pipe.X,
                (int)(pipe.GapY + pipe.GapHeight),
                (int)pipe.Width,
                1000);

            return birdRect.IntersectsWith(top) || birdRect.IntersectsWith(bottom);

        }

        private bool CheckCircleCollision(float x1, float y1, float r1, float x2, float y2, float r2)
        {
            float dx = x1 - x2;
            float dy = y1 - y2;
            return dx * dx + dy * dy <= (r1 + r2) * (r2 + r1);
        }

        private void TriggerGameOver()
        {
            IsGameOver = true;
            OnHit?.Invoke();
            _save.Save();
        }

        /// <summary>
        /// Прыжок птицы.
        /// </summary>
        public void Jump()
        {
            if (IsGameOver)
                return;
            Player.Flap();
            OnFlap?.Invoke();
        }
    }
}
