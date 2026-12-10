namespace WaterTreatmentSystem.Infrastructure
{
    /// <summary>
    /// يضيف ترويسات الأمان القياسية لكل استجابة (CSP، منع التأطير، منع تخمين نوع المحتوى...).
    /// كل السكربتات والأنماط تُحمّل محلياً من wwwroot، لذلك سياسة CSP صارمة ولا تسمح بأي سكربت مضمّن.
    /// </summary>
    public sealed class SecurityHeadersMiddleware
    {
        private const string ContentSecurityPolicy =
            "default-src 'self'; " +
            "script-src 'self'; " +
            "style-src 'self'; " +
            "img-src 'self' data:; " +
            "font-src 'self'; " +
            "connect-src 'self'; " +
            "form-action 'self'; " +
            "frame-ancestors 'none'; " +
            "base-uri 'self'; " +
            "object-src 'none'";

        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

        public Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers["Content-Security-Policy"] = ContentSecurityPolicy;
                headers["X-Content-Type-Options"] = "nosniff";
                headers["X-Frame-Options"] = "DENY";
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
                headers["Cross-Origin-Opener-Policy"] = "same-origin";
                headers.Remove("X-Powered-By");
                headers.Remove("Server");
                return Task.CompletedTask;
            });

            return _next(context);
        }
    }
}
