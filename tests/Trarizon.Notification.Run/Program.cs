using System;
interface IServiceProvider { }
interface IServiceCollection { }
static class Ext
{
    public static IServiceCollection AddSingleton<TService>(this IServiceCollection s, Func<IServiceProvider, TService> f) where TService : class => s;
    public static IServiceCollection AddSingleton<TService, TImplementation>(this IServiceCollection s, Func<IServiceProvider, TImplementation> f) where TService : class where TImplementation : class, TService => s;
}
class Foo { }
class P
{
    static void Main()
    {
        IServiceCollection services = null!;
        services.AddSingleton(sp => new Foo());
    }
}
