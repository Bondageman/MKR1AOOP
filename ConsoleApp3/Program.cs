using System;
using System.Collections.Generic;

namespace RectangleChainApp
{
    public record ImmutableRectangle(int X, int Y, int Width, int Height)
    {
        public void Draw()
        {
            Console.WriteLine($"Прямокутник: [X:{X}, Y:{Y}, W:{Width}, H:{Height}]");
        }
    }

    public class RectangleCanvas
    {
        private readonly List<ImmutableRectangle> history = new();
        private ImmutableRectangle current;

        public RectangleCanvas(int x, int y, int width, int height)
        {
            current = new ImmutableRectangle(x, y, width, height);
            history.Add(current);
        }

        public void MoveTo(int newX, int newY)
        {
            current = current with { X = newX, Y = newY };
            history.Add(current);
            Console.WriteLine($"Координати змінено ({newX}, {newY}). створ нову ланку ланцюга");
        }

        public void Update()
        {
            Console.WriteLine("промальовування ланцюжка");
            foreach (var rect in history)
            {
                rect.Draw();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var canvas = new RectangleCanvas(0, 0, 100, 50);

            canvas.MoveTo(10, 20);
            canvas.MoveTo(35, 45);
            canvas.MoveTo(100, 100);

            canvas.Update();
        }
    }
}