using System;
using SFML.Graphics;
using SFML.Window;
using SFML.System;

class Program
{
    static RenderWindow window;
    static void Main()
    {
        window = new RenderWindow(new VideoMode(800, 600), "Game");
        window.Closed += Window_Closed;
        window.SetFramerateLimit(60);

        CircleShape circle = new CircleShape(50);
        circle.FillColor = Color.Red;

        while (window.IsOpen == true)
        {
            window.Clear();
            window.DispatchEvents();

            Vector2i mousePos = Mouse.GetPosition(window);
            circle.Position = new Vector2f(mousePos.X - circle.Radius, mousePos.Y - circle.Radius);
            circle.Radius = (circle.Position.X / 800 + circle.Position.Y / 600) * 25;
            window.Draw(circle);

            window.Display();
        }
    }

    private static void Window_Closed(object sender, EventArgs e)
    {
        window.Close();
    }
}