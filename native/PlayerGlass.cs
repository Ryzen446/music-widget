using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using MusicWidget.NativeMini;

namespace MusicWidget.NativeApp
{
    internal sealed class EdgeLight
    {
        private readonly TranslateTransform lightOffset = new TranslateTransform();
        private readonly RadialGradientBrush pointer;

        // The light only moves on input. WPF animates its opacity independently
        // of the audio timer, and there is no frame callback or screen capture.
        internal EdgeLight(FrameworkElement host)
        {
            pointer = (RadialGradientBrush)GlassFrame.ReflectedAura(Colors.White, 116, new Point(.5, 0), .5, 1).Clone();
            pointer.Opacity = 0;
            host.MouseEnter += Enter;
            host.MouseMove += Move;
            host.MouseLeave += Leave;
        }

        internal void Detach(FrameworkElement host)
        {
            host.MouseEnter -= Enter;
            host.MouseMove -= Move;
            host.MouseLeave -= Leave;
            pointer.BeginAnimation(Brush.OpacityProperty, null);
        }

        private void Enter(object sender, MouseEventArgs args)
        {
            Move(sender, args);
            FadeLight(1);
        }

        private void Move(object sender, MouseEventArgs args)
        {
            double x = args.GetPosition((IInputElement)sender).X;
            if (Math.Abs(x - lightOffset.X) >= 1) lightOffset.X = x;
        }

        private void Leave(object sender, MouseEventArgs args) { FadeLight(0); }

        private void FadeLight(double target)
        {
            double start = pointer.Opacity;
            pointer.Opacity = target;
            pointer.BeginAnimation(Brush.OpacityProperty, Glass.Transition(start, target, target > 0 ? 170 : 300, Glass.Ease));
        }

        internal void Draw(DrawingContext dc, Rect bounds, double radius)
        {
            dc.PushClip(new RectangleGeometry(bounds, radius, radius));
            dc.PushTransform(lightOffset);
            dc.DrawRectangle(pointer, null, new Rect(-82, 0, 164, 8));
            dc.Pop();
            dc.Pop();
        }
    }

    // DWM supplies the live blurred scene behind the root surface.
    internal sealed class PlayerGlass : CardMaterial
    {
        private EdgeLight pointer;
        private Color lastAura;
        private Brush wash, reflection;

        internal PlayerGlass(Color aura, double radius) : base(aura, null, radius) { }

        internal void SetLight(FrameworkElement host, bool enabled)
        {
            if (enabled == (pointer != null)) return;
            if (pointer != null) pointer.Detach(host);
            pointer = enabled ? new EdgeLight(host) : null;
            InvalidateVisual();
        }

        private void Tint()
        {
            // Let the aura tint the transmitted light, with a neutral highlight
            // even for pure black. Limit the white wash behind light text.
            double lightness = (.213 * Aura.R + .715 * Aura.G + .072 * Aura.B) / 255;
            Color tone = Glass.Mix(Aura, Color.FromRgb(9, 12, 24), .90 - .55 * lightness);
            wash = Glass.Solid(Glass.Alpha(tone, (byte)(24 + 18 * lightness)));
            reflection = GlassFrame.ReflectedAura(Glass.Mix(Aura, LiquidGlass.Ice, .88), 33,
                new Point(.89, .17), .82, .89);
            lastAura = Aura;
        }

        protected override void DrawSurface(DrawingContext dc, Size size, double radius)
        {
            if (size.Width < 16 || size.Height < 16) return;
            if (wash == null || lastAura != Aura) Tint();
            var bounds = new Rect(size);
            dc.DrawRoundedRectangle(wash, null, bounds, radius, radius);
            dc.DrawRoundedRectangle(reflection, null, bounds, radius, radius);
            LiquidGlass.DrawFrame(dc, size, radius);
            if (pointer != null) pointer.Draw(dc, bounds, radius);
        }
    }
}
