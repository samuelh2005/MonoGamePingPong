using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Arch.Core;
using System;

namespace MonoGamePingPong.Core
{

    // Components
    public record struct PlayerInputComponent(PlayerIndex PlayerIndex);
    public record struct PositionComponent(float X, float Y);
    public record struct VelocityComponent(float Dx, float Dy);
    public record struct TextureComponent(Texture2D Texture);

    /// <summary>
    /// The main class for the game, responsible for managing game components, settings, 
    /// and platform-specific configurations.
    /// </summary>
    public class MonoGamePingPongGame : ApplicationBase
    {
        private Texture2D _playerTexture;
        private World _world;
        private Entity _playerEntity;

        public MonoGamePingPongGame() : base("MonoGame Ping Pong", 1280, 720, false)
        {
            _world = World.Create();
            _playerEntity = Entity.Null;
        }

        protected override void Initialize()
        {
            Console.WriteLine("Initializing MonoGame Ping Pong Game...");
            base.Initialize();
        }

        protected override void LoadContent()
        {
            Console.WriteLine("Loading game content...");
            base.LoadContent();
            _playerTexture = Content.Load<Texture2D>("Sprites/player");
        }

        protected override void Update(GameTime gameTime)
        {
            // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
                || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (_playerEntity == Entity.Null)
            {
                Console.WriteLine("Creating player entity...");
                _playerEntity = _world.Create(
                    new PlayerInputComponent(PlayerIndex.One),
                    new PositionComponent(0f, 0f),
                    new VelocityComponent(20f, 20f),
                    new TextureComponent(_playerTexture)
                );
            }

            var query = new QueryDescription().WithAll<PositionComponent, VelocityComponent>();
            _world.Query(in query, (Entity entity, ref PositionComponent pos, ref VelocityComponent vel) => {
                pos.X += vel.Dx * (float)gameTime.ElapsedGameTime.TotalSeconds;
                pos.Y += vel.Dy * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }); 

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            SpriteBatch.Begin();

            var query = new QueryDescription().WithAll<PositionComponent, TextureComponent>();
            _world.Query(in query, (Entity entity, ref PositionComponent pos, ref TextureComponent tex) => {
                SpriteBatch.Draw(
                    tex.Texture,
                    new Vector2(pos.X, pos.Y),
                    null,
                    Color.White,
                    0f,
                    // Centre the texture on the position
                    new Vector2(tex.Texture.Width / 2f, tex.Texture.Height / 2f),
                    1f,
                    SpriteEffects.None,
                    0f
                );
            });

            SpriteBatch.End();

            base.Draw(gameTime);
        }
    }
}