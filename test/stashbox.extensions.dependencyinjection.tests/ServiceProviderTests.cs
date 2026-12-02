using System;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Stashbox.Extensions.DependencyInjection.Tests;

public class ServiceProviderTests
{
    [Fact]
    public void ServiceProvider_Resolution_Tests()
    {
        var services = new ServiceCollection();
        services.AddTransient(typeof(SpAware));

        var serviceProvider = services.UseStashbox();
        
        Assert.IsType<StashboxServiceProvider>(serviceProvider.GetRequiredService<SpAware>().ServiceProvider);
#if HAS_IS_SERVICE
        Assert.IsType<StashboxServiceProvider>(serviceProvider.GetRequiredService<SpAware>().ServiceProviderIsService);
#endif
#if HAS_KEYED
        Assert.IsType<StashboxServiceProvider>(serviceProvider.GetRequiredService<SpAware>().ServiceProviderIsKeyedService);
#endif
        Assert.IsType<StashboxServiceProvider>(serviceProvider.GetRequiredService<IServiceProvider>());
    }
    
    [Fact]
    public void Named_Result_Tests()
    {
        var services = new ServiceCollection();
        var serviceProvider = services.UseStashbox();
        
        Assert.Null(serviceProvider.GetService(typeof(Service1)));
        Assert.Null(serviceProvider.GetService<Service1>());
        
        Assert.Throws<InvalidOperationException>(() => serviceProvider.GetRequiredService(typeof(Service1)));
        Assert.Throws<InvalidOperationException>(() => serviceProvider.GetRequiredService<Service1>());
    }
    
#if NET10_0_OR_GREATER
    [Fact]
    public void Keyed_Attribute_Inheritance()
    {
        var services = new ServiceCollection();
        services.AddKeyedTransient(typeof(Service1), "a");
        services.AddKeyedTransient(typeof(Service2), "a");
        var serviceProvider = services.UseStashbox();
        
        Assert.NotNull(serviceProvider.GetKeyedService(typeof(Service2), "a"));
    }
#endif
    
    interface IService { }
    
    interface IService2 { }

    class Service1 : IService { }
    
#if NET10_0_OR_GREATER
    class Service2([FromKeyedServices] Service1 service)
    {
        public Service1 Service { get; } = service;
    }
#endif

    class SpAware
    {
#if HAS_IS_SERVICE
        public IServiceProviderIsService ServiceProviderIsService { get; }
#endif
#if HAS_KEYED
        public IServiceProviderIsKeyedService ServiceProviderIsKeyedService { get; }
#endif
        public IServiceProvider ServiceProvider { get; }

        public SpAware(IServiceProvider serviceProvider
#if HAS_IS_SERVICE
            , IServiceProviderIsService serviceProviderIsService
#endif
#if HAS_KEYED
            , IServiceProviderIsKeyedService serviceProviderIsKeyedService
#endif
            )
        {
#if HAS_IS_SERVICE
            ServiceProviderIsService = serviceProviderIsService;
#endif
#if HAS_KEYED
            ServiceProviderIsKeyedService = serviceProviderIsKeyedService;
#endif
            ServiceProvider = serviceProvider;
        }
    }
}