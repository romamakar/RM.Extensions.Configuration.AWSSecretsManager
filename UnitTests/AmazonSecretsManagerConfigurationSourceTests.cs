using Amazon;
using Amazon.Runtime;
using Amazon.SecretsManager;
using Microsoft.Extensions.Configuration;
using RM.Extensions.Configuration.AWSSecretsManager.Models;
using System.Reflection;

namespace UnitTests;

public class AmazonSecretsManagerConfigurationSourceTests
{
    [Fact]
    public void BuildThrowsError_WithoutConfigurator_UsesDefaultOptions()
    {
        var source = new AmazonSecretsManagerConfigurationSource(
            credentials: null,
            region: null,
            configure: null);

        Assert.Throws<AmazonClientException>(() => source.Build(new ConfigurationBuilder()));       
    }

    [Fact]
    public void Build_WithRegion_CreatesClientUsingThatRegion()
    {
        var source = new AmazonSecretsManagerConfigurationSource(
            credentials: new AnonymousAWSCredentials(),
            region: RegionEndpoint.EUCentral1,
            configure: null);

        var provider = source.Build(new ConfigurationBuilder());

        var secretsProvider = Assert.IsType<AmazonSecretsManagerConfigurationProvider>(provider);
        var client = GetPrivateField<IAmazonSecretsManager>(secretsProvider, "_client");
        var amazonClient = Assert.IsType<AmazonSecretsManagerClient>(client);

        Assert.Equal(RegionEndpoint.EUCentral1.SystemName, amazonClient.Config.RegionEndpoint.SystemName);
    }

    private static T? GetPrivateField<T>(object instance, string fieldName)
    {
        var field = instance.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.NotNull(field);

        return (T?)field.GetValue(instance);
    }
}
