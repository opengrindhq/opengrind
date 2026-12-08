using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// When the credential store refuses, the person is told, and a key that is still stored stays removable.
public class APIKeyFailuresTests
{
    /// Holds one key and refuses every change to it.
    private sealed class RefusingBackend(string? stored) : ISecretBackend
    {
        public string? Read(string service, string account) => stored;
        public void Write(string secret, string service, string account) => throw new APIKeyStoreError.Keychain("save", -25308, "refused");
        public void Delete(string service, string account) => throw new APIKeyStoreError.Keychain("delete", -25308, "refused");
    }

    private static APIKeyController Controller(string? stored)
    {
        var keys = new APIKeyStore(new RefusingBackend(stored), new Dictionary<string, string>());
        var controller = new APIKeyController(APIKeyAccount.Custom, keys);
        controller.Refresh();
        return controller;
    }

    [Fact]
    public async Task AFailedSaveSaysWhyAndKeepsWhatWasPasted()
    {
        var controller = Controller(null);
        Assert.Null(controller.Failure);
        controller.Draft = "sk-new";
        await controller.Save();
        Assert.True(controller.Failure?.Contains("couldn't save") == true);
        Assert.Equal("sk-new", controller.Draft);
        Assert.False(controller.HasKey, "nothing was stored before or after");
    }

    [Fact]
    public async Task AFailedSaveOverAKeyLeavesItRemovable()
    {
        var controller = Controller("sk-old-key-value");
        controller.Draft = "sk-new";
        await controller.Save();
        Assert.NotNull(controller.Failure);
        Assert.True(controller.HasKey);
    }

    [Fact]
    public void AFailedRemoveSaysWhyAndCanBeTriedAgain()
    {
        var controller = Controller("sk-old-key-value");
        controller.Remove();
        Assert.True(controller.Failure?.Contains("couldn't delete") == true);
        Assert.True(controller.HasKey, "the key is still stored");
        controller.Remove();
        Assert.True(controller.HasKey, "a second failure doesn't forget it");
    }

    [Fact]
    public void AWorkingKeyHasNoFailure()
    {
        var controller = Controller("sk-old-key-value");
        Assert.Null(controller.Failure);
        Assert.True(controller.HasKey);
    }

    [Fact]
    public async Task APastedKeyIsSavedMaskedAndNeverShownWhole()
    {
        var keys = new APIKeyStore(new InMemorySecretBackend(), new Dictionary<string, string>());
        var controller = new APIKeyController(APIKeyAccount.Custom, keys);
        controller.Refresh();
        Assert.Equal("No key", controller.Summary);
        controller.Draft = "  sk-test-0123456789abcdef \n";
        await controller.Save();
        Assert.Equal("", controller.Draft);
        Assert.True(controller.HasKey);
        Assert.DoesNotContain("0123456789abcdef", controller.Summary);
        Assert.Equal(APIKeyController.KeyStateType.Saved, controller.KeyState);
        Assert.True(controller.LooksGood);
        controller.Remove();
        Assert.False(controller.HasKey);
        Assert.Equal("No key", controller.Summary);
    }
}
