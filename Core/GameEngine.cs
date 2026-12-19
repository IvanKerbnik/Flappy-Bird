using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using Flappy_Bird.Models;

namespace Flappy_Bird.Core
{
    /// <summary>Состояние игры.</summary>
    public enum GameState
    {
        /// <summary>Меню.</summary>
        Menu,

        /// <summary>Игра.</summary>
        Playing,

        /// <summary>Пауза.</summary>
        Paused,

        /// <summary>Проигрыш.</summary>
        GameOver
    }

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

        /// <summary>Состояние.</summary>
        public GameState State { get; set; } = GameState.Menu;

        /// <summary>Смещение для параллакса.</summary>
        public float ParallaxOffset { get; private set; }

        /// <summary>Текущий ветер.</summary>
        public float Wind { get; private set; } = 0f;

        private const float BaseGravity = 900f;
        private float _spawnTimer = 0f;
        private float _windTimer = 0f;
        private float _scale = 1f;
        private readonly Random _rnd = new Random();
        private readonly GameSaveData _save;

        /// <summary>Событие прыжка.</summary>
        public event Action OnFlap;

        /// <summary>Событие очка.</summary>
        public event Action OnScore;

        /// <summary>Событие удара.</summary>
        public event Action OnHit;
        /// <summary>Событие нового рекорда.</summary>
        public event Action OnNewHighScore;

        /// <summary>
        /// Конструктор движка.
        /// </summary>
        public GameEngine(GameSaveData save)
        {
            _save = save;
            Player = new Bird { X = 120, Y = 300 };
            Pipes = new List<Pipe>();
            Coins = new List<Coin>();
        }
        /// <summary>Сброс уровня.</summary>
        public void ResetLevel()
        {
            Player = new Bird { X = 120, Y = 300 };
            Pipes.Clear();
            Coins.Clear();
            Score = 0;
            _spawnTimer = 0;
            _windTimer = 0;
            Wind = 0;
            State = GameState.Playing;
        }

        /// <summary>
        /// Обновление логики.
        /// </summary>
        public void Update (float dt, int width, int height)
        {

            if (Player.X < 60 * _scale) Player.X = 60 * _scale;
            if (Player.X > width - 60 * _scale) Player.X = width - 60 * _scale;

            if (State != GameState.Playing) return;

            _scale = Math.Min(width / 800f, height / 600f);
            if (_scale <= 0) _scale = 1f;

            Player.BaseRadius = 16f * _scale;

            ParallaxOffset += _save.ScrollSpeed * dt * 0.5f;

            if (Level == 3)
            {
                _windTimer -= dt;
                if (_windTimer <= 0)
                {
                    _windTimer = 2f + (float)_rnd.NextDouble() * 2f;
                    Wind = ((float)_rnd.NextDouble() * 2f - 1f) * 0.6f;
                }
            }
            else Wind = 0;
            float gravity = BaseGravity * _save.GravityMultiplier * (Level == 3 ? 1.15f : 1f) * _scale;
            Player.VelocityY += gravity * dt;
            Player.Y += Player.VelocityY * dt;
            Player.X += Wind * 100f * dt;
            if (Player.X < 60) Player.X = 60;
            if (Player.X > width-60) Player.X = width-60;

            if (Player.Y < 0) { Player.Y = 0; Player.VelocityY=0; }
            if (Player.Y > height) { TriggerGameOver();return; }


            Player.Angle = Math.Max(-30f, Math.Min(90f, Player.VelocityY * 0.1f));

            if (Player.WingTimer > 0)
            {
                Player.WingTimer -= dt;
                if (Player.WingTimer <=0) Player.WingPhase = 0;
            }

            if (Player.HasShied)
            {
                Player.ShiedTimer -= dt;
                if (Player.ShiedTimer <=0)
                    Player.HasShied = false;
            }

            if (Player.SmallTimer > 0)
            {
                Player.SmallTimer-= dt;
                if (Player.SmallTimer <= 0) Player.Scale = 1.0f;
            }

            _spawnTimer += dt;
            if(_spawnTimer > 1.6f)
            {
                _spawnTimer = 0;
                SpawnPipe(width, height);
            }

            float speed = _save.ScrollSpeed * (Level == 3 ? 1.25f : 1f) * _scale;

            for (int i = Pipes.Count -1; i >= 0; i--)
            {
                var pipe = Pipes[i];
                pipe.X -= speed * dt;

                if (Level == 2)
                    pipe.GapY += (float)Math.Sin(pipe.X * 0.01f) * 50f * dt;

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
                c.X -= speed * dt;

                if (CheckCircle(Player.X, Player.Y, Player.Radius, c.X , c.Y, c.Rarius))
                {
                    switch (c.Type)
                    {
                        case BonusType.Shield:
                            Player.HasShied = true;
                            Player.ShiedTimer = 8f;
                            break;
                        case BonusType.Small:
                            Player.Scale = 0.65f;
                            Player.SmallTimer = 6f;
                            break;
                        default:
                            Score += 5;
                            break;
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

        /// <summary>Пересчитывает позиции и размеры объектов под новый размер окна.</summary>
        /// <param name="width">Новая ширина.</param>
        /// <param name="height">Новая высота.</param>
        public void Rescale(int width, int height)
        {
            float newScale = Math.Min(width / 800f, height / 600f);
            if (newScale <= 0) newScale = 1f;
            if (Math.Abs(newScale - _scale) < 0.001f) return;

            float ratio = newScale / _scale;

            foreach (var p in Pipes)
            {
                p.X *= ratio;
                p.GapY *= ratio;
                p.GapHeight *= ratio;
                p.Width *= ratio;
            }

            foreach (var c in Coins)
            {
                c.X *= ratio;
                c.Y *= ratio;
                c.Rarius *= ratio;
            }

            Player.X *= ratio;
            Player.Y *= ratio;
            Player.BaseRadius *= ratio;

            _scale = newScale;
        }

        private void SpawnPipe(int width, int height)
        {
            float gap = _save.PipeGap * (Level == 3 ? 0.7f : 1f) * _scale;
            float minGapY = 120f * _scale;
            float maxGapY = height - gap - 120f * _scale;
            float gapY = (float)(_rnd.NextDouble() * (maxGapY - minGapY) + minGapY);

            float pipeWidth = 60f * _scale;
            Pipes.Add(new Pipe { X = width + 100 * _scale, GapY = gapY, GapHeight = gap, Width = pipeWidth });

            if (_rnd.Next(0, 100) < 50)
            {
                BonusType type = BonusType.Coin;
                int r = _rnd.Next(0, 100);
                if (r < 8) type = BonusType.Shield;
                else if (r < 16) type = BonusType.Small;

                Coins.Add(new Coin
                {
                    X = width + 130 * _scale,
                    Y = gapY + gap / 2,
                    Type = type,
                    Rarius = 12f * _scale
                });
            }
        }

        private bool CheckPipeCollision(Pipe p)
        {
            var bird = new Rectangle(
                (int)(Player.X - Player.Radius),
                (int)(Player.Y - Player.Radius),
                (int)(Player.Radius * 2),
                (int)(Player.Radius * 2));

            var top = new Rectangle(
                (int)p.X,
                0,
                (int)p.Width,
                (int)p.GapY);

            var bottom = new Rectangle(
                (int)p.X,
                (int)(p.GapY + p.GapHeight),
                (int)p.Width,
                2000);

            return bird.IntersectsWith(top) || bird.IntersectsWith(bottom);

        }

        private bool CheckCircle(float x1, float y1, float r1, float x2, float y2, float r2)
        {
            float dx = x1 - x2;
            float dy = y1 - y2;
            return dx * dx + dy * dy <= (r1 + r2) * (r2 + r1);
        }

        private void TriggerGameOver()
        {
            State = GameState.GameOver;
            OnHit?.Invoke();
            _save.Save();
        }

        /// <summary>
        /// Прыжок птицы.
        /// </summary>
        public void Jump()
        {
            if (State != GameState.Playing) return;
            Player.Flap(-350f * _scale);
            OnFlap?.Invoke();
        }
    }
}
