using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AntigravityBoot
{
    internal sealed class BootConfig
    {
        public string Text = "welcome range";
        public string Font = "Segoe Script, Freestyle Script, Brush Script MT, cursive";
        public double FontSize = 96;
        public int DurationMs = 4100;
        public string TargetExe = "";
        public string TargetArgs = "";
        public string TargetWorkDir = "";

        public static BootConfig Load(string baseDir)
        {
            var cfg = new BootConfig();
            string localPath = System.IO.Path.Combine(baseDir, "config.local.ini");
            string defaultPath = System.IO.Path.Combine(baseDir, "config.ini");
            string path = File.Exists(localPath) ? localPath : (File.Exists(defaultPath) ? defaultPath : null);
            if (path == null) return cfg;

            try
            {
                foreach (string rawLine in File.ReadAllLines(path, Encoding.UTF8))
                {
                    string line = rawLine.Trim();
                    if (string.IsNullOrEmpty(line) || line.StartsWith("#") || line.StartsWith(";")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;

                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string val = line.Substring(eq + 1).Trim();

                    if (key == "text" && !string.IsNullOrEmpty(val)) cfg.Text = val;
                    else if (key == "font" && !string.IsNullOrEmpty(val)) cfg.Font = val + ", Segoe Script, cursive";
                    else if (key == "fontsize")
                    {
                        double fs;
                        if (double.TryParse(val, out fs) && fs >= 24 && fs <= 220) cfg.FontSize = fs;
                    }
                    else if (key == "durationms")
                    {
                        int dur;
                        if (int.TryParse(val, out dur) && dur >= 2200 && dur <= 12000) cfg.DurationMs = dur;
                    }
                    else if (key == "targetexe") cfg.TargetExe = Environment.ExpandEnvironmentVariables(val);
                    else if (key == "targetargs") cfg.TargetArgs = Environment.ExpandEnvironmentVariables(val);
                    else if (key == "targetworkdir") cfg.TargetWorkDir = Environment.ExpandEnvironmentVariables(val);
                }
            }
            catch
            {
            }

            return cfg;
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            var cfg = BootConfig.Load(AppDomain.CurrentDomain.BaseDirectory);
            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnMainWindowClose;
            var win = new SplashWindow(cfg);
            app.MainWindow = win;
            app.Run(win);
        }
    }

    internal sealed class SplashWindow : Window
    {
        private readonly BootConfig _cfg;
        private readonly Grid _root;
        private readonly Grid _haloContainer;
        private readonly Grid _textContainer;
        private readonly TranslateTransform _textTransform;
        private readonly ScaleTransform _textScale;
        private readonly TranslateTransform _revealCurtainTransform;
        private readonly TranslateTransform _eraseCurtainTransform;
        private readonly Grid _logoContainer;
        private readonly ScaleTransform _logoScale;
        private readonly Grid _brandClipGrid;
        private readonly System.Windows.Shapes.Path _outlinePath;

        private bool _closing;
        private bool _appLaunched;

        private const string AntigravitySvgPath =
            "M21.751 22.607c1.34 1.005 3.35.335 1.508-1.508C17.73 15.74 18.904 1 12.037 1 5.17 1 6.342 15.74.815 21.1c-2.01 2.009.167 2.511 1.507 1.506 5.192-3.517 4.857-9.714 9.715-9.714 4.857 0 4.522 6.197 9.714 9.715z";

        public SplashWindow(BootConfig cfg)
        {
            _cfg = cfg;
            Title = "Antigravity";
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowState = WindowState.Maximized;
            AllowsTransparency = false;
            Background = Brushes.Black;
            Topmost = true;
            ShowInTaskbar = false;
            Cursor = Cursors.None;

            _root = new Grid
            {
                Background = Brushes.Black,
                ClipToBounds = true
            };

            _haloContainer = BuildAmbientHalo();
            _haloContainer.Opacity = 0;
            _root.Children.Add(_haloContainer);

            _textContainer = BuildWelcomeText(
                _cfg,
                out _textTransform,
                out _textScale,
                out _revealCurtainTransform,
                out _eraseCurtainTransform);
            _root.Children.Add(_textContainer);

            _logoContainer = BuildAntigravityLogo(
                out _logoScale,
                out _brandClipGrid,
                out _outlinePath);
            _root.Children.Add(_logoContainer);

            Content = _root;

            Loaded += OnLoaded;
            MouseDown += delegate { FinishSplash(); };
            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Escape || e.Key == Key.Space || e.Key == Key.Enter)
                {
                    FinishSplash();
                }
            };
        }

        private static Grid BuildAmbientHalo()
        {
            var grid = new Grid
            {
                Width = 540,
                Height = 540,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };

            grid.Children.Add(MakeHaloEllipse(0.48, 0.30, Color.FromArgb(38, 255, 228, 50)));
            grid.Children.Add(MakeHaloEllipse(0.65, 0.42, Color.FromArgb(32, 252, 65, 61)));
            grid.Children.Add(MakeHaloEllipse(0.32, 0.54, Color.FromArgb(32, 0, 185, 92)));
            grid.Children.Add(MakeHaloEllipse(0.50, 0.70, Color.FromArgb(52, 49, 134, 255)));

            return grid;
        }

        private static Ellipse MakeHaloEllipse(double cx, double cy, Color centerColor)
        {
            var brush = new RadialGradientBrush
            {
                GradientOrigin = new Point(cx, cy),
                Center = new Point(cx, cy),
                RadiusX = 0.50,
                RadiusY = 0.50
            };
            brush.GradientStops.Add(new GradientStop(centerColor, 0.0));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(0, centerColor.R, centerColor.G, centerColor.B), 1.0));
            brush.Freeze();

            return new Ellipse
            {
                Fill = brush,
                IsHitTestVisible = false
            };
        }

        private static Grid BuildWelcomeText(
            BootConfig cfg,
            out TranslateTransform textTranslate,
            out ScaleTransform textScale,
            out TranslateTransform revealTransform,
            out TranslateTransform eraseTransform)
        {
            var container = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                ClipToBounds = true,
                IsHitTestVisible = false
            };

            var rainbow = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0.5),
                EndPoint = new Point(1, 0.5)
            };
            rainbow.GradientStops.Add(new GradientStop(Color.FromRgb(0xFF, 0x3B, 0x9A), 0.00));
            rainbow.GradientStops.Add(new GradientStop(Color.FromRgb(0xFF, 0x6B, 0x4A), 0.20));
            rainbow.GradientStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xD0, 0x38), 0.42));
            rainbow.GradientStops.Add(new GradientStop(Color.FromRgb(0x34, 0xD3, 0x99), 0.64));
            rainbow.GradientStops.Add(new GradientStop(Color.FromRgb(0x38, 0xBD, 0xF8), 0.83));
            rainbow.GradientStops.Add(new GradientStop(Color.FromRgb(0x63, 0x66, 0xF1), 1.00));
            rainbow.Freeze();

            textTranslate = new TranslateTransform(0, 6);
            textScale = new ScaleTransform(0.985, 0.985);
            var tg = new TransformGroup();
            tg.Children.Add(textScale);
            tg.Children.Add(textTranslate);

            var tb = new TextBlock
            {
                Text = cfg.Text,
                FontFamily = new FontFamily(cfg.Font),
                FontSize = cfg.FontSize,
                FontWeight = FontWeights.Normal,
                Foreground = rainbow,
                Padding = new Thickness(42, 24, 52, 28),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = tg
            };
            container.Children.Add(tb);

            var revealBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0.5),
                EndPoint = new Point(1, 0.5)
            };
            revealBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 0.0));
            revealBrush.GradientStops.Add(new GradientStop(Color.FromArgb(255, 0, 0, 0), 0.18));
            revealBrush.GradientStops.Add(new GradientStop(Color.FromArgb(255, 0, 0, 0), 1.0));
            revealBrush.Freeze();

            revealTransform = new TranslateTransform(0, 0);
            var revealCurtain = new Border
            {
                Background = revealBrush,
                Margin = new Thickness(-260, -10, -260, -10),
                RenderTransform = revealTransform
            };
            container.Children.Add(revealCurtain);

            var eraseBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0.5),
                EndPoint = new Point(1, 0.5)
            };
            eraseBrush.GradientStops.Add(new GradientStop(Color.FromArgb(255, 0, 0, 0), 0.0));
            eraseBrush.GradientStops.Add(new GradientStop(Color.FromArgb(255, 0, 0, 0), 0.82));
            eraseBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            eraseBrush.Freeze();

            eraseTransform = new TranslateTransform(-2000, 0);
            var eraseCurtain = new Border
            {
                Background = eraseBrush,
                Margin = new Thickness(-260, -10, -260, -10),
                RenderTransform = eraseTransform
            };
            container.Children.Add(eraseCurtain);

            return container;
        }

        private static Grid BuildAntigravityLogo(
            out ScaleTransform logoScale,
            out Grid brandClipGrid,
            out System.Windows.Shapes.Path outlinePath)
        {
            logoScale = new ScaleTransform(0.91, 0.91);
            var container = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Opacity = 0,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = logoScale,
                IsHitTestVisible = false
            };

            var viewbox = new Viewbox
            {
                Width = 216,
                Height = 216,
                Stretch = Stretch.Uniform
            };

            var canvas = new Canvas
            {
                Width = 28,
                Height = 28
            };

            Geometry rawGeom = Geometry.Parse(AntigravitySvgPath);
            var shiftedGeom = new GeometryGroup();
            shiftedGeom.Children.Add(rawGeom);
            shiftedGeom.Transform = new TranslateTransform(2, 2);
            shiftedGeom.Freeze();

            brandClipGrid = new Grid
            {
                Width = 28,
                Height = 28,
                Clip = shiftedGeom,
                Opacity = 0
            };

            brandClipGrid.Children.Add(new Rectangle
            {
                Width = 28,
                Height = 28,
                Fill = new SolidColorBrush(Color.FromRgb(0x31, 0x86, 0xFF))
            });

            brandClipGrid.Children.Add(MakeZoneRect(0.24, 0.49, 0.44, Color.FromRgb(0x00, 0xC8, 0x64), Color.FromRgb(0x00, 0xB9, 0x5C)));
            brandClipGrid.Children.Add(MakeZoneRect(0.72, 0.29, 0.42, Color.FromRgb(0xFC, 0x41, 0x3D), Color.FromRgb(0xFA, 0x44, 0x38)));
            brandClipGrid.Children.Add(MakeZoneRect(0.46, 0.10, 0.36, Color.FromRgb(0xFF, 0xE4, 0x32), Color.FromRgb(0xFF, 0xD4, 0x26)));
            brandClipGrid.Children.Add(MakeZoneRect(0.52, 0.86, 0.54, Color.FromRgb(0x2D, 0x7E, 0xFF), Color.FromRgb(0x31, 0x86, 0xFF)));

            var sheen = new LinearGradientBrush
            {
                StartPoint = new Point(0.5, 0.05),
                EndPoint = new Point(0.5, 0.55)
            };
            sheen.GradientStops.Add(new GradientStop(Color.FromArgb(56, 255, 255, 255), 0.0));
            sheen.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 1.0));
            sheen.Freeze();
            brandClipGrid.Children.Add(new Rectangle { Width = 28, Height = 28, Fill = sheen });

            canvas.Children.Add(brandClipGrid);

            var outlineBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0.1, 0.9),
                EndPoint = new Point(0.85, 0.1)
            };
            outlineBrush.GradientStops.Add(new GradientStop(Color.FromRgb(0x31, 0x86, 0xFF), 0.00));
            outlineBrush.GradientStops.Add(new GradientStop(Color.FromRgb(0x00, 0xB9, 0x5C), 0.32));
            outlineBrush.GradientStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xE4, 0x32), 0.62));
            outlineBrush.GradientStops.Add(new GradientStop(Color.FromRgb(0xFC, 0x41, 0x3D), 0.84));
            outlineBrush.GradientStops.Add(new GradientStop(Color.FromRgb(0x31, 0x86, 0xFF), 1.00));
            outlineBrush.Freeze();

            outlinePath = new System.Windows.Shapes.Path
            {
                Data = shiftedGeom,
                Stroke = outlineBrush,
                StrokeThickness = 0.42,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeDashArray = new DoubleCollection { 195, 195 },
                StrokeDashOffset = 195,
                Opacity = 0.95
            };
            canvas.Children.Add(outlinePath);

            viewbox.Child = canvas;
            container.Children.Add(viewbox);
            return container;
        }

        private static Rectangle MakeZoneRect(double cx, double cy, double r, Color inner, Color mid)
        {
            var rg = new RadialGradientBrush
            {
                GradientOrigin = new Point(cx, cy),
                Center = new Point(cx, cy),
                RadiusX = r,
                RadiusY = r
            };
            rg.GradientStops.Add(new GradientStop(Color.FromArgb(255, inner.R, inner.G, inner.B), 0.0));
            rg.GradientStops.Add(new GradientStop(Color.FromArgb(224, mid.R, mid.G, mid.B), 0.5));
            rg.GradientStops.Add(new GradientStop(Color.FromArgb(0, mid.R, mid.G, mid.B), 1.0));
            rg.Freeze();

            return new Rectangle { Width = 28, Height = 28, Fill = rg };
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            double span = Math.Max(900, _textContainer.ActualWidth + 540);
            _eraseCurtainTransform.X = -span;

            var sineEase = new SineEase { EasingMode = EasingMode.EaseInOut };
            var cubicOut = new CubicEase { EasingMode = EasingMode.EaseOut };

            _revealCurtainTransform.BeginAnimation(
                TranslateTransform.XProperty,
                new DoubleAnimation(0, span, TimeSpan.FromMilliseconds(1600))
                {
                    BeginTime = TimeSpan.FromMilliseconds(50),
                    EasingFunction = sineEase
                });

            _textTransform.BeginAnimation(
                TranslateTransform.YProperty,
                new DoubleAnimation(6, 0, TimeSpan.FromMilliseconds(1600))
                {
                    BeginTime = TimeSpan.FromMilliseconds(50),
                    EasingFunction = cubicOut
                });

            _textScale.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                new DoubleAnimation(0.985, 1.0, TimeSpan.FromMilliseconds(1600))
                {
                    BeginTime = TimeSpan.FromMilliseconds(50),
                    EasingFunction = cubicOut
                });
            _textScale.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                new DoubleAnimation(0.985, 1.0, TimeSpan.FromMilliseconds(1600))
                {
                    BeginTime = TimeSpan.FromMilliseconds(50),
                    EasingFunction = cubicOut
                });

            _eraseCurtainTransform.BeginAnimation(
                TranslateTransform.XProperty,
                new DoubleAnimation(-span, 0, TimeSpan.FromMilliseconds(900))
                {
                    BeginTime = TimeSpan.FromMilliseconds(2000),
                    EasingFunction = sineEase
                });

            _logoContainer.BeginAnimation(
                OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(550))
                {
                    BeginTime = TimeSpan.FromMilliseconds(2400),
                    EasingFunction = cubicOut
                });

            _logoScale.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                new DoubleAnimation(0.91, 1.0, TimeSpan.FromMilliseconds(1250))
                {
                    BeginTime = TimeSpan.FromMilliseconds(2400),
                    EasingFunction = cubicOut
                });
            _logoScale.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                new DoubleAnimation(0.91, 1.0, TimeSpan.FromMilliseconds(1250))
                {
                    BeginTime = TimeSpan.FromMilliseconds(2400),
                    EasingFunction = cubicOut
                });

            _haloContainer.BeginAnimation(
                OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(1100))
                {
                    BeginTime = TimeSpan.FromMilliseconds(2450),
                    EasingFunction = cubicOut
                });

            _outlinePath.BeginAnimation(
                System.Windows.Shapes.Shape.StrokeDashOffsetProperty,
                new DoubleAnimation(195, 0, TimeSpan.FromMilliseconds(1050))
                {
                    BeginTime = TimeSpan.FromMilliseconds(2400),
                    EasingFunction = cubicOut
                });

            _brandClipGrid.BeginAnimation(
                OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(850))
                {
                    BeginTime = TimeSpan.FromMilliseconds(2750),
                    EasingFunction = cubicOut
                });

            _outlinePath.BeginAnimation(
                OpacityProperty,
                new DoubleAnimation(0.95, 0, TimeSpan.FromMilliseconds(550))
                {
                    BeginTime = TimeSpan.FromMilliseconds(3200),
                    EasingFunction = cubicOut
                });

            int launchDelay = Math.Max(1500, _cfg.DurationMs - 1600);
            var launchTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(launchDelay) };
            launchTimer.Tick += delegate
            {
                launchTimer.Stop();
                LaunchTargetApp();
            };
            launchTimer.Start();

            var endTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(_cfg.DurationMs) };
            endTimer.Tick += delegate
            {
                endTimer.Stop();
                FinishSplash();
            };
            endTimer.Start();
        }

        private void LaunchTargetApp()
        {
            if (_appLaunched) return;
            _appLaunched = true;

            try
            {
                if (!string.IsNullOrEmpty(_cfg.TargetExe) && File.Exists(_cfg.TargetExe))
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = _cfg.TargetExe,
                        Arguments = _cfg.TargetArgs ?? "",
                        UseShellExecute = string.IsNullOrEmpty(_cfg.TargetArgs)
                    };
                    if (!string.IsNullOrEmpty(_cfg.TargetWorkDir) && Directory.Exists(_cfg.TargetWorkDir))
                    {
                        psi.WorkingDirectory = _cfg.TargetWorkDir;
                    }
                    if (!psi.UseShellExecute)
                    {
                        psi.WindowStyle = ProcessWindowStyle.Hidden;
                    }
                    Process.Start(psi);
                    return;
                }

                string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                string[] candidates =
                {
                    System.IO.Path.Combine(localAppData, @"Programs\Antigravity\Antigravity.exe"),
                    System.IO.Path.Combine(localAppData, @"Antigravity\Antigravity.exe"),
                    System.IO.Path.Combine(pf, @"Antigravity\Antigravity.exe")
                };

                foreach (string exe in candidates)
                {
                    if (File.Exists(exe))
                    {
                        Process.Start(new ProcessStartInfo { FileName = exe, UseShellExecute = true });
                        return;
                    }
                }
            }
            catch
            {
            }
        }

        private void FinishSplash()
        {
            if (_closing) return;
            _closing = true;
            LaunchTargetApp();

            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(280))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };
            fadeOut.Completed += delegate
            {
                Close();
            };
            _haloContainer.BeginAnimation(OpacityProperty, fadeOut);
            _logoContainer.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(280)));
            _textContainer.BeginAnimation(OpacityProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(200)));
        }
    }
}
