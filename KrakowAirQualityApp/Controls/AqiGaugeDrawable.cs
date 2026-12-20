
using System;
using Microsoft.Maui.Graphics;

namespace KrakowAirQualityApp.Controls;

public class AqiGaugeDrawable : IDrawable
{
    public int? Aqi { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float centerX = dirtyRect.Center.X;
        float centerY = dirtyRect.Height - 12;
        float radius = Math.Min(dirtyRect.Width / 2 - 22, dirtyRect.Height - 25);

        Color[] colors =
        {
            Color.FromArgb("#56B5A2"),
            Color.FromArgb("#A6CC7B"),
            Color.FromArgb("#E9C75F"),
            Color.FromArgb("#EDA15B"),
            Color.FromArgb("#E47472"),
            Color.FromArgb("#9662A0")
        };

        canvas.StrokeSize = 13;
        canvas.StrokeLineCap = LineCap.Round;

        for (int band = 0; band < 6; band++)
        {
            canvas.StrokeColor = colors[band];

            float start = band / 6f + 0.006f;
            float end = (band + 1) / 6f - 0.006f;

            for (int i = 0; i < 20; i++)
            {
                float t1 = start + (end - start) * i / 20;
                float t2 = start + (end - start) * (i + 1) / 20;

                float angle1 = MathF.PI * (1 - t1);
                float angle2 = MathF.PI * (1 - t2);

                float x1 = centerX + radius * MathF.Cos(angle1);
                float y1 = centerY - radius * MathF.Sin(angle1);

                float x2 = centerX + radius * MathF.Cos(angle2);
                float y2 = centerY - radius * MathF.Sin(angle2);

                canvas.DrawLine(x1, y1, x2, y2);
            }
        }

        if (Aqi.HasValue)
        {
            float progress = Math.Clamp(Aqi.Value / 120f, 0f, 1f);
            float angle = MathF.PI * (1 - progress);

            float x = centerX + radius * MathF.Cos(angle);
            float y = centerY - radius * MathF.Sin(angle);

            canvas.FillColor = Colors.White;
            canvas.FillCircle(x, y, 10);

            canvas.StrokeColor = Color.FromArgb("#254D63");
            canvas.StrokeSize = 3;
            canvas.DrawCircle(x, y, 10);
        }
    }
}
