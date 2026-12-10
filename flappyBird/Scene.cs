using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Reflection.Metadata;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace flappyBird
{
    internal class Scene : IDisposable
    {
        ContentManager content;
        public bool isDisposed;

        public Scene(ContentManager content)
        {
            this.content = content;
            this.content.RootDirectory = content.RootDirectory;
        }
        public virtual void Initialize()
        {
            LoadContent();
        }
        public virtual void LoadContent() { }

        public virtual void UnloadContent()
        {
            content.Unload();
        }

        public virtual void Update(GameTime gameTime) { }

        public virtual void Draw(GameTime gameTime) { }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                return;
            }
            
            if (disposing)
            {
                UnloadContent();
                content.Dispose();
            }
            disposing = true;
        }
    }
}
