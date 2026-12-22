using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MusicWidget.NativeMini
{
    // One light model shared by the outer surface, the controls and the wells.
    // No desktop sampling or per-control visual effects. The inherited switch
    // also reaches controls created by templates and virtualized list rows.
    internal static class LiquidGlass
    {
        internal static readonly DependencyProperty EnabledProperty = DependencyProperty.RegisterAttached(
            "Enabled", typeof(bool), typeof(LiquidGlass), new FrameworkPropertyMetadata(false,
                FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsRender));

        internal static bool Enabled(DependencyObject element)
        {
            return (bool)element.GetValue(EnabledProperty);
        }

        internal static readonly Color Ice = Color.FromRgb(207, 233, 255);
        private static readonly Color Pearl = Color.FromRgb(255, 242, 228);
        private static readonly Brush Face = Ramp(90,
            Stop(Ice, 35, 0), Stop(Ice, 9, .21), Stop(Ice, 0, .57),
            Stop(Colors.White, 2, .77), Stop(Pearl, 21, 1));
        private static readonly BitmapSource[] Bevel = BuildBevel(12);
        private static readonly Brush KeyLight = GlassFrame.ReflectedAura(Colors.White, 112, new Point(.18, 0), .29, 1);
        private static readonly Brush Bounce = GlassFrame.ReflectedAura(Ice, 62, new Point(.80, 1), .36, 1);

        private static class Large
        {
            internal static readonly BitmapSource[] Bevel = BuildBevel(21);
        }

        private static readonly Brush Hollow = Ramp(90,
            Stop(Colors.Black, 42, 0), Stop(Colors.Black, 0, .32),
            Stop(Ice, 0, .67), Stop(Ice, 18, 1));
        internal static readonly Brush Rail = Ramp(90,
            Stop(Colors.Black, 150, 0), Stop(Colors.Black, 65, .69), Stop(Ice, 80, 1));
        internal static readonly Brush RailLight = Ramp(90,
            Stop(Colors.White, 190, 0), Stop(Colors.White, 29, .37),
            Stop(Ice, 0, .65), Stop(Colors.White, 105, 1));
        internal static readonly Brush Knob = Ramp(78,
            Stop(Colors.White, 167, 0), Stop(Ice, 65, .34), Stop(Ice, 42, .57), Stop(Colors.White, 100, 1));
        internal static readonly Pen RailFocus = PenFor(Glass.InkBrush, .65);

        private static Pen PenFor(Brush brush, double thickness)
        {
            var pen = new Pen(brush, thickness);
            if (brush.IsFrozen) pen.Freeze();
            return pen;
        }

        private static GradientStop Stop(Color color, byte alpha, double position)
        {
            return new GradientStop(Glass.Alpha(color, alpha), position);
        }

        private static Brush Ramp(double angle, params GradientStop[] stops)
        {
            var brush = new LinearGradientBrush(new GradientStopCollection(stops), angle);
            brush.Freeze();
            return brush;
        }

        // Bake the distance and surface normal of a quarter circle once. The
        // straight strips have constant normals. Only their length changes when
        // resizing, so the curved highlights stay sharp at any aspect ratio.
        private static BitmapSource[] BuildBevel(int radius)
        {
            int side = radius * 3;
            var maps = new BitmapSource[9];
            for (int i = 0; i < maps.Length; ++i)
            {
                if (i == 4) continue;
                int col = i % 3, row = i / 3;
                int w = col == 1 ? 1 : side, h = row == 1 ? 1 : side;
                byte[] pixels = new byte[4 * w * h];
                for (int y = 0; y < h; ++y)
                for (int x = 0; x < w; ++x)
                {
                    double nx = col == 1 ? 0 : x + .5 - (col == 0 ? side : 0);
                    double ny = row == 1 ? 0 : y + .5 - (row == 0 ? side : 0);
                    double length = Math.Sqrt(nx * nx + ny * ny);
                    double depth = (side - length) / 3;
                    // Centre the specular peak inside the silhouette. A soft
                    // half-pixel shoulder prevents broken arcs at 100% scaling.
                    if (depth < -.65) continue;
                    double light = (-.6 * nx - .8 * ny) / length;
                    double specular = Math.Pow(Math.Abs(light), 8) * (light > 0 ? .73 : .55);
                    double rim = (.22 + specular) * Math.Exp(-2.1 * (depth - .54) * (depth - .54));
                    double inner = (.12 + specular * .33) * Math.Exp(-.36 * Math.Abs(depth - 1.8));
                    double shadow = .12 * Math.Exp(-2.6 * (depth - 1.65) * (depth - 1.65));
                    double shine = rim + inner - shadow;
                    Color hue = shine < 0 ? Color.FromRgb(5, 7, 15) :
                        rim > .15 ? Colors.White : light > 0 ? Ice : Pearl;
                    int offset = (y * w + x) * 4;
                    pixels[offset] = hue.B;
                    pixels[offset + 1] = hue.G;
                    pixels[offset + 2] = hue.R;
                    pixels[offset + 3] = (byte)Math.Round(255 * Math.Min(1, Math.Abs(shine)));
                }
                maps[i] = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, pixels, 4 * w);
                maps[i].Freeze();
            }
            return maps;
        }


        internal static void DrawFrame(DrawingContext dc, Size size, double radius, bool inset = false)
        {
            if (size.Width < 1 || size.Height < 1) return;
            var bounds = new Rect(size);
            double r = Math.Min(radius, Math.Min(size.Width, size.Height) * .5);
            dc.DrawRoundedRectangle(inset ? Hollow : Face, null, bounds, r, r);
            var maps = r >= 17 ? Large.Bevel : Bevel;
            if (inset) dc.PushOpacity(.36);
            for (int i = 0; i < maps.Length; ++i)
            {
                if (i == 4) continue;
                int col = i % 3, row = i / 3;
                if ((col == 1 && size.Width <= 2 * r) || (row == 1 && size.Height <= 2 * r)) continue;
                double x = col == 0 ? 0 : col == 1 ? r : size.Width - r;
                double y = row == 0 ? 0 : row == 1 ? r : size.Height - r;
                dc.DrawImage(maps[i], new Rect(x, y, col == 1 ? size.Width - 2 * r : r, row == 1 ? size.Height - 2 * r : r));
            }
            if (inset) { dc.Pop(); return; }
            var clip = new RectangleGeometry(bounds, r, r);
            clip.Freeze();
            dc.PushClip(clip);
            double band = Math.Min(6, size.Height * .16);
            dc.DrawRectangle(KeyLight, null, new Rect(0, 0, size.Width, band));
            dc.DrawRectangle(Bounce, null, new Rect(0, size.Height - band * 1.6, size.Width, band * 1.6));
            dc.Pop();
        }

        // Freeze only the neutral highlights. Aura, hover, selection and focus
        // remain separate, so they never invalidate the shared geometry cache.
        private static class Controls
        {
            internal static readonly Dictionary<Rect, DrawingGroup> Raised = new Dictionary<Rect, DrawingGroup>();
            internal static readonly Dictionary<Rect, DrawingGroup> Wells = new Dictionary<Rect, DrawingGroup>();
        }

        internal static void DrawControl(DrawingContext dc, Rect bounds, double radius, bool inset = false)
        {
            if (bounds.Width < 1 || bounds.Height < 1) return;
            radius = Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2);
            var cache = inset ? Controls.Wells : Controls.Raised;
            var key = new Rect(radius, 0, bounds.Width, bounds.Height);
            DrawingGroup lens;
            if (!cache.TryGetValue(key, out lens))
            {
                lens = new DrawingGroup { Opacity = inset ? 1 : bounds.Width > bounds.Height * 2 ? .59 : .79 };
                using (var canvas = lens.Open()) DrawFrame(canvas, bounds.Size, radius, inset);
                lens.Freeze();
                // Circular buttons have a fractional inset even at 100% DPI.
                // Don't fill the cache with intermediate sizes of stretching thumbs.
                if (cache.Count < 64 && (bounds.Width == bounds.Height ||
                    bounds.Height == Math.Round(bounds.Height))) cache.Add(key, lens);
            }
            if (bounds.X == 0 && bounds.Y == 0) dc.DrawDrawing(lens);
            else
            {
                dc.PushTransform(new TranslateTransform(bounds.X, bounds.Y));
                dc.DrawDrawing(lens);
                dc.Pop();
            }
        }

        internal static Brush Progress(Color aura)
        {
            var tone = Glass.Mix(aura, Color.FromRgb(195, 213, 249), .52);
            return Ramp(0, Stop(Glass.Mix(Colors.White, tone, .72), 234, 0),
                Stop(Glass.Mix(Colors.White, tone, .29), 246, .82),
                Stop(Glass.Mix(Colors.White, tone, .54), 252, 1));
        }
    }
}
