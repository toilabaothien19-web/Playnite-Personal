using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Playnite.Controls
{
    /// <summary>
    /// Interaction logic for FadeImage.xaml
    /// </summary>
    public partial class FadeImage : UserControl
    {
        private enum CurrentImage
        {
            Image1,
            Image2,
            None
        }

        private CurrentImage currentImage = CurrentImage.None;
        private object currentSource = null;
        private System.Timers.Timer sourceChangeTimer = new System.Timers.Timer() { AutoReset = false };
        private object newSource;
        private readonly SynchronizationContext context;

        internal Storyboard Image1FadeIn;
        internal Storyboard Image2FadeIn;
        internal Storyboard Image1FadeOut;
        internal Storyboard Image2FadeOut;
        internal Storyboard stateAnim;
        internal Storyboard BorderDarkenFadeOut;

        public double SourceUpdateDelay { get; set; } = 0;

        #region AnimationEnabled

        public static readonly DependencyProperty AnimationEnabledProperty = DependencyProperty.Register(
            nameof(AnimationEnabled),
            typeof(bool),
            typeof(FadeImage),
            new PropertyMetadata(true));

        public bool AnimationEnabled
        {
            get { return (bool)GetValue(AnimationEnabledProperty); }
            set { SetValue(AnimationEnabledProperty, value); }
        }

        #endregion AnimationEnabled

        #region Source

        public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
            nameof(Source),
            typeof(object),
            typeof(FadeImage),
            new PropertyMetadata(null, SourceChanged));

        public object Source
        {
            get { return GetValue(SourceProperty); }
            set { SetValue(SourceProperty, value); }
        }

        #endregion Source

        #region ImageOpacityMask

        public static readonly DependencyProperty ImageOpacityMaskProperty = DependencyProperty.Register(
            nameof(ImageOpacityMask),
            typeof(Brush),
            typeof(FadeImage),
            new PropertyMetadata());

        public Brush ImageOpacityMask
        {
            get { return (Brush)GetValue(ImageOpacityMaskProperty); }
            set { SetValue(ImageOpacityMaskProperty, value); }
        }

        #endregion ImageOpacityMask

        #region ImageDarkeningBrush

        public static readonly DependencyProperty ImageDarkeningBrushProperty = DependencyProperty.Register(
            nameof(ImageDarkeningBrush),
            typeof(Brush),
            typeof(FadeImage),
            new PropertyMetadata());

        public Brush ImageDarkeningBrush
        {
            get { return (Brush)GetValue(ImageDarkeningBrushProperty); }
            set { SetValue(ImageDarkeningBrushProperty, value); }
        }

        #endregion ImageDarkeningBrush

        #region Stretch

        public static readonly DependencyProperty StretchProperty = DependencyProperty.Register(
            nameof(Stretch),
            typeof(Stretch),
            typeof(FadeImage),
            new PropertyMetadata(Stretch.UniformToFill));

        public Stretch Stretch
        {
            get { return (Stretch)GetValue(StretchProperty); }
            set { SetValue(StretchProperty, value); }
        }

        #endregion Strech

        #region IsBlurEnabled

        public static readonly DependencyProperty IsBlurEnabledProperty = DependencyProperty.Register(
            nameof(IsBlurEnabled),
            typeof(bool),
            typeof(FadeImage),
            new PropertyMetadata(false, BlurSettingChanged));

        public bool IsBlurEnabled
        {
            get { return (bool)GetValue(IsBlurEnabledProperty); }
            set { SetValue(IsBlurEnabledProperty, value); }
        }

        #endregion IsBlurEnabled

        #region BlurAmount

        public static readonly DependencyProperty BlurAmountProperty = DependencyProperty.Register(
            nameof(BlurAmount),
            typeof(int),
            typeof(FadeImage),
            new PropertyMetadata(10, BlurSettingChanged));

        public int BlurAmount
        {
            get { return (int)GetValue(BlurAmountProperty); }
            set { SetValue(BlurAmountProperty, value); }
        }

        #endregion IsBlurEnabled

        #region HighQualityBlur

        public static readonly DependencyProperty HighQualityBlurProperty = DependencyProperty.Register(
            nameof(HighQualityBlurProperty),
            typeof(bool),
            typeof(FadeImage),
            new PropertyMetadata(false, BlurSettingChanged));

        public bool HighQualityBlur
        {
            get { return (bool)GetValue(HighQualityBlurProperty); }
            set { SetValue(HighQualityBlurProperty, value); }
        }

        #endregion HighQualityBlur

        public FadeImage()
        {
            InitializeComponent();
            context = SynchronizationContext.Current;
            Image1FadeIn = (Storyboard)TryFindResource("Image1FadeIn");
            Image2FadeIn = (Storyboard)TryFindResource("Image2FadeIn");
            Image1FadeOut = (Storyboard)TryFindResource("Image1FadeOut");
            Image2FadeOut = (Storyboard)TryFindResource("Image2FadeOut");
            BorderDarkenFadeOut = (Storyboard)TryFindResource("BorderDarkenFadeOut");
            Image1FadeOut.Completed += Image1FadeOut_Completed;
            Image2FadeOut.Completed += Image2FadeOut_Completed;
            BorderDarkenFadeOut.Completed += BorderDarkenOut_Completed;
            sourceChangeTimer.Elapsed += (_, __) => context.Send((___) => LoadNewSource(), null);
        }

        ~FadeImage()
        {
            sourceChangeTimer.Dispose();
        }

        private void Image1FadeOut_Completed(object sender, EventArgs e)
        {
            Image1.Source = null;
            Image1.UpdateLayout();
            // [Personal build] Was a blocking GC.Collect() on the UI thread after every background change,
            // which caused a visible hitch when switching games. Let the GC decide, without blocking.
            GC.Collect(2, GCCollectionMode.Optimized, false);
        }

        private void Image2FadeOut_Completed(object sender, EventArgs e)
        {
            Image2.Source = null;
            Image2.UpdateLayout();
        }

        private void BorderDarkenOut_Completed(object sender, EventArgs e)
        {
            BorderDarken.Opacity = 0;
        }

        private static void BlurSettingChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (FadeImage)obj;
            if (control.Source == null)
            {
                return;
            }

            // [Personal build] Blur is baked into the displayed bitmap (see LoadNewSource), so reload the current image.
            control.currentSource = null;
            control.newSource = control.Source;
            control.LoadNewSource();
        }

        // [Personal build] Large blur radii are pre-rendered into a small bitmap once per image instead of running
        // a live full-window BlurEffect. The live effect is re-evaluated on every frame of the fade animations, and on
        // every frame anything above it changes when hardware acceleration is disabled (software rendering).
        private const int PrerenderBlurMinRadius = 15;
        private const int PrerenderBlurMaxWidth = 960;

        private static bool ShouldPrerenderBlur(bool blurEnabled, int blurAmount)
        {
            return blurEnabled && blurAmount >= PrerenderBlurMinRadius;
        }

        // Decoding a smaller bitmap is fine when it's going to be heavily blurred anyway: saves RAM and decode time.
        private static object GetBlurDecodeSource(object source, int blurAmount)
        {
            if (source is BitmapLoadProperties props && props.MaxDecodePixelWidth > 0)
            {
                var factor = Math.Min(4, Math.Max(1, blurAmount / PrerenderBlurMinRadius));
                var width = Math.Max(480, props.MaxDecodePixelWidth / factor);
                if (width < props.MaxDecodePixelWidth)
                {
                    return new BitmapLoadProperties(width, 0, props.DpiScale, props.Scaling) { Source = props.Source };
                }
            }

            return source;
        }

        private BitmapSource CreateBlurredImage(BitmapSource image, int blurAmount, bool highQuality)
        {
            try
            {
                // Work on a small copy, details are blurred away anyway.
                BitmapSource input = image;
                if (image.PixelWidth > PrerenderBlurMaxWidth)
                {
                    var downscale = (double)PrerenderBlurMaxWidth / image.PixelWidth;
                    input = new TransformedBitmap(image, new ScaleTransform(downscale, downscale));
                }

                var width = input.PixelWidth;
                var height = input.PixelHeight;
                if (width <= 0 || height <= 0)
                {
                    return null;
                }

                // Blur radius is specified in DIPs of the rendered control, convert it to pixels of the small bitmap.
                var dpi = VisualTreeHelper.GetDpi(this);
                var renderWidth = ActualWidth * dpi.DpiScaleX;
                var renderHeight = ActualHeight * dpi.DpiScaleY;
                var renderScale = 1.0;
                if (renderWidth > 0 && renderHeight > 0)
                {
                    renderScale = Stretch == Stretch.UniformToFill || Stretch == Stretch.Fill
                        ? Math.Max(renderWidth / width, renderHeight / height)
                        : Math.Min(renderWidth / width, renderHeight / height);
                }

                var radius = Math.Max(1.0, blurAmount * dpi.DpiScaleX / renderScale);
                var visual = new DrawingVisual
                {
                    Effect = new BlurEffect()
                    {
                        KernelType = KernelType.Gaussian,
                        Radius = radius,
                        RenderingBias = highQuality ? RenderingBias.Quality : RenderingBias.Performance
                    }
                };

                using (var dc = visual.RenderOpen())
                {
                    dc.DrawImage(input, new Rect(0, 0, width, height));
                }

                var target = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
                target.Render(visual);
                target.Freeze();
                return target;
            }
            catch (Exception e)
            {
                SDK.LogManager.GetLogger().Error(e, "Failed to pre-render blurred image.");
                return null;
            }
        }

        private static void SourceChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (FadeImage)obj;
            control.newSource = args.NewValue;

            if (control.SourceUpdateDelay > 0)
            {
                control.sourceChangeTimer.Enabled = false;
                control.sourceChangeTimer.Interval = control.SourceUpdateDelay;
                control.sourceChangeTimer.Enabled = true;
            }
            else
            {
                control.LoadNewSource();
            }
        }

        private async void LoadNewSource()
        {
            sourceChangeTimer.Enabled = false;
            if (newSource?.Equals(currentSource) == true)
            {
                return;
            }

            var blurAmount = BlurAmount;
            var blurEnabled = IsBlurEnabled;
            var highQuality = HighQualityBlur;
            var prerenderBlur = ShouldPrerenderBlur(blurEnabled, blurAmount);
            BitmapSource image = null;
            var requestedSource = newSource;
            currentSource = newSource;
            if (newSource != null)
            {
                var loadSource = prerenderBlur ? GetBlurDecodeSource(newSource, blurAmount) : newSource;
                image = await Task.Factory.StartNew(() =>
                {
                    if (loadSource is string str)
                    {
                        return ImageSourceManager.GetImage(str, false);
                    }
                    else if (loadSource is BitmapLoadProperties props)
                    {
                        return ImageSourceManager.GetImage(props.Source, false, props);
                    }
                    else
                    {
                        return null;
                    }
                });

                // [Personal build] Source changed again while this one was loading: the newer load will show its image,
                // don't run a second, stale fade transition.
                if (!ReferenceEquals(requestedSource, currentSource))
                {
                    return;
                }
            }

            if (prerenderBlur && image != null)
            {
                var blurred = CreateBlurredImage(image, blurAmount, highQuality);
                if (blurred != null)
                {
                    image = blurred;
                    ImageHolder.Effect = null;
                }
                else
                {
                    prerenderBlur = false;
                }
            }

            if (blurEnabled && !prerenderBlur)
            {
                // Small radius: live effect is cheap enough (original behavior).
                if (ImageHolder.Effect == null || (ImageHolder.Effect is BlurEffect live && live.Radius != blurAmount))
                {
                    ImageHolder.Effect = new BlurEffect()
                    {
                        KernelType = KernelType.Gaussian,
                        Radius = blurAmount,
                        RenderingBias = highQuality ? RenderingBias.Quality : RenderingBias.Performance
                    };
                }
            }
            else if (!blurEnabled || image != null)
            {
                // Blur disabled, or the new image already has blur baked in.
                // (When only fading out to no image, keep the effect so the old image doesn't turn sharp.)
                ImageHolder.Effect = null;
            }

            if (AnimationEnabled)
            {
                if (image == null)
                {
                    if (currentImage == CurrentImage.None)
                    {
                        return;
                    }

                    if (currentImage == CurrentImage.Image1)
                    {
                        Image1FadeOut.Begin();
                        BorderDarkenFadeOut.Begin();
                    }
                    else if (currentImage == CurrentImage.Image2)
                    {
                        Image2FadeOut.Begin();
                        BorderDarkenFadeOut.Begin();
                    }

                    currentImage = CurrentImage.None;
                }
                else
                {
                    if (currentImage == CurrentImage.None)
                    {
                        Image1FadeOut.Stop();
                        Image1.Source = image;
                        Image1FadeIn.Begin();
                        BorderDarken.Opacity = 1;
                        BorderDarkenFadeOut.Stop();
                        currentImage = CurrentImage.Image1;
                    }
                    else if (currentImage == CurrentImage.Image1)
                    {
                        Image2FadeOut.Stop();
                        Image2.Source = image;
                        Image2FadeIn.Begin();
                        Image1FadeOut.Begin();
                        BorderDarken.Opacity = 1;
                        BorderDarkenFadeOut.Stop();
                        currentImage = CurrentImage.Image2;
                    }
                    else if (currentImage == CurrentImage.Image2)
                    {
                        Image1FadeOut.Stop();
                        Image1.Source = image;
                        Image1FadeIn.Begin();
                        Image2FadeOut.Begin();
                        BorderDarken.Opacity = 1;
                        BorderDarkenFadeOut.Stop();
                        currentImage = CurrentImage.Image1;
                    }
                }
            }
            else
            {
                if (currentImage == CurrentImage.Image1)
                {
                    Image1.Source = image;
                }
                else if (currentImage == CurrentImage.Image2)
                {
                    Image2.Source = image;
                }
                else
                {
                    Image1.Source = image;
                    currentImage = CurrentImage.Image1;
                }
            }
        }
    }
}
