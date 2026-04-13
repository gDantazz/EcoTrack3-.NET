using Xunit;

namespace EcoTrack.Tests.Integration.Fixtures;

/// <summary>
/// Collection definition for sharing the WebApplicationFactory across integration test classes.
/// Tests in this collection share the same factory instance, reducing startup overhead.
/// </summary>
[CollectionDefinition("EcoTrack API Collection")]
public class EcoTrackApiCollection : ICollectionFixture<EcoTrackWebApplicationFactory>
{
    // This class has no code; it exists solely to apply [CollectionDefinition]
    // and link the EcoTrackWebApplicationFactory fixture to the collection.
}
