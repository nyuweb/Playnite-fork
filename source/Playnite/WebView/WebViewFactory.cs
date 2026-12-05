using Playnite.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Playnite.WebView
{
    public class WebViewFactory : IWebViewFactory
    {
        private PlayniteSettings appSettings;

        public WebViewFactory(PlayniteSettings settings)
        {
            appSettings = settings;
        }

        public IWebView CreateOffscreenView()
        {
            CefTools.EnsureInitialized();
            return new OffscreenWebView();
        }

        public IWebView CreateOffscreenView(WebViewSettings settings)
        {
            CefTools.EnsureInitialized();
            return new OffscreenWebView(settings);
        }

        public IWebView CreateView(int width, int height)
        {
            CefTools.EnsureInitialized();
            return new WebView(
                new WebViewSettings() { WindowWidth = width, WindowHeight = height },
                appSettings.UseCompositionWebViewRenderer);
        }

        public IWebView CreateView(int width, int height, Color background)
        {
            CefTools.EnsureInitialized();
            return new WebView(
                new WebViewSettings() { WindowWidth = width, WindowHeight = height, WindowBackground = background },
                appSettings.UseCompositionWebViewRenderer);
        }

        public IWebView CreateView(WebViewSettings settings)
        {
            CefTools.EnsureInitialized();
            return new WebView(settings, appSettings.UseCompositionWebViewRenderer);
        }
    }
}
