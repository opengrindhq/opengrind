using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Session;

namespace OpenGrind.App;

[JsonSerializable(typeof(Dictionary<string, string>))]
internal sealed partial class FileSecretJsonContext : JsonSerializerContext;

/// Linux secret storage (the Mac's Keychain and Windows' Credential Manager): uses the freedesktop Secret Service
/// (`libsecret-1.so.0` via non-variadic `secret_password_*v_sync` calls so ABI is safe on both x64 and arm64), and
/// falls back transparently to a strictly `0600` `$XDG_DATA_HOME/OpenGrind/.secrets` file when no D-Bus keyring
/// daemon is running (minimal WMs, headless sessions, SSH, CI).
public static class CredentialManager
{
    private static readonly Lazy<FileSecretStore> fallbackStore = new(() => new FileSecretStore(DefaultFallbackPath()));

    public static string DefaultFallbackPath()
    {
        if (Environment.GetEnvironmentVariable("OPENGRIND_SECRETS_FILE") is { Length: > 0 } explicitFile)
            return explicitFile;
        var xdgData = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
        var baseDir = !string.IsNullOrWhiteSpace(xdgData)
            ? xdgData
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share");
        return Path.Combine(baseDir, "OpenGrind", ".secrets");
    }

    private static bool UseLibSecret() =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OPENGRIND_SECRETS_FILE"))
        && !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DBUS_SESSION_BUS_ADDRESS"))
        && LibSecretNative.IsAvailable;

    /// The secret, or null when there is none.
    public static string? Read(string service, string account)
    {
        if (UseLibSecret() && LibSecretNative.TryRead(service, account, out var secret))
            return secret ?? fallbackStore.Value.Read(service, account);
        return fallbackStore.Value.Read(service, account);
    }

    /// Creates or replaces the secret.
    public static void Write(string secret, string service, string account, string label)
    {
        if (UseLibSecret() && LibSecretNative.TryWrite(secret, service, account, label))
        {
            // Keep fallback clean if we successfully stored in the system keyring.
            try { fallbackStore.Value.Delete(service, account); } catch { }
            return;
        }
        fallbackStore.Value.Write(secret, service, account);
    }

    /// Removes the secret; removing a missing one is not an error.
    public static void Delete(string service, string account)
    {
        if (UseLibSecret()) LibSecretNative.TryDelete(service, account);
        fallbackStore.Value.Delete(service, account);
    }
}

/// Strict `0600` JSON file secret store used when no Secret Service daemon is available (and directly in unit tests).
internal sealed class FileSecretStore
{
    private readonly string path;
    private readonly Lock gate = new();

    public FileSecretStore(string path)
    {
        this.path = path;
    }

    private static string Key(string service, string account) => $"{service}/{account}";

    public string? Read(string service, string account)
    {
        lock (gate)
        {
            var map = LoadLocked();
            return map.TryGetValue(Key(service, account), out var value) ? value : null;
        }
    }

    public void Write(string secret, string service, string account)
    {
        lock (gate)
        {
            var map = LoadLocked();
            map[Key(service, account)] = secret;
            SaveLocked(map);
        }
    }

    public void Delete(string service, string account)
    {
        lock (gate)
        {
            if (!File.Exists(path)) return;
            var map = LoadLocked();
            if (!map.Remove(Key(service, account))) return;
            SaveLocked(map);
        }
    }

    private Dictionary<string, string> LoadLocked()
    {
        if (!File.Exists(path)) return new Dictionary<string, string>(StringComparer.Ordinal);
        try
        {
            var json = File.ReadAllText(path, Encoding.UTF8);
            var parsed = JsonSerializer.Deserialize(json, FileSecretJsonContext.Default.DictionaryStringString);
            return parsed is not null
                ? new Dictionary<string, string>(parsed, StringComparer.Ordinal)
                : new Dictionary<string, string>(StringComparer.Ordinal);
        }
        catch (Exception e)
        {
            Log.Error($"Secret store read failed: {e.Message}");
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }
    }

    private void SaveLocked(Dictionary<string, string> map)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
            if (!OperatingSystem.IsWindows())
                try { File.SetUnixFileMode(dir, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute); } catch { }
        }

        var tmp = $"{path}.{Guid.NewGuid():N}.tmp";
        var bytes = JsonSerializer.SerializeToUtf8Bytes(map, FileSecretJsonContext.Default.DictionaryStringString);
        try
        {
            var options = new FileStreamOptions
            {
                Mode = FileMode.CreateNew,
                Access = FileAccess.Write,
                Share = FileShare.None,
            };
            if (!OperatingSystem.IsWindows())
                options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            using (var stream = new FileStream(tmp, options))
            {
                stream.Write(bytes);
                stream.Flush(flushToDisk: true);
            }
            if (!OperatingSystem.IsWindows())
                File.SetUnixFileMode(tmp, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            File.Move(tmp, path, overwrite: true);
            if (!OperatingSystem.IsWindows())
                File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        }
        catch (Exception e)
        {
            try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
            throw new APIKeyStoreError.Keychain("save", -1, e.Message);
        }
    }
}

/// Non-variadic `libsecret-1.so.0` + `libglib-2.0.so.0` bindings (`secret_password_*v_sync`) loaded dynamically at runtime.
internal static unsafe class LibSecretNative
{
    private const int SecretSchemaNone = 0;

    private static readonly bool available;
    private static readonly delegate* unmanaged[Cdecl]<nint, int, nint, nint> schemaNewV;
    private static readonly delegate* unmanaged[Cdecl]<nint, nint, nint, nint, nint, nint, nint*, int> passwordStoreV;
    private static readonly delegate* unmanaged[Cdecl]<nint, nint, nint, nint*, nint> passwordLookupV;
    private static readonly delegate* unmanaged[Cdecl]<nint, nint, nint, nint*, int> passwordClearV;
    private static readonly delegate* unmanaged[Cdecl]<nint, void> passwordFree;
    private static readonly delegate* unmanaged[Cdecl]<nint, nint, nint> hashTableNew;
    private static readonly delegate* unmanaged[Cdecl]<nint, nint, nint, int> hashTableInsert;
    private static readonly delegate* unmanaged[Cdecl]<nint, void> hashTableUnref;
    private static readonly delegate* unmanaged[Cdecl]<nint, void> errorFree;
    private static readonly nint strHashFn;
    private static readonly nint strEqualFn;
    private static readonly nint schema;
    private static readonly nint collectionDefault;
    private static readonly nint attrServiceKey;
    private static readonly nint attrAccountKey;

    static LibSecretNative()
    {
        if (!OperatingSystem.IsLinux()) return;
        if (!NativeLibrary.TryLoad("libsecret-1.so.0", out var libSecret)) return;
        if (!NativeLibrary.TryLoad("libglib-2.0.so.0", out var libGlib)) return;

        if (!NativeLibrary.TryGetExport(libSecret, "secret_schema_newv", out var pSchemaNewV)
            || !NativeLibrary.TryGetExport(libSecret, "secret_password_storev_sync", out var pStoreV)
            || !NativeLibrary.TryGetExport(libSecret, "secret_password_lookupv_sync", out var pLookupV)
            || !NativeLibrary.TryGetExport(libSecret, "secret_password_clearv_sync", out var pClearV)
            || !NativeLibrary.TryGetExport(libSecret, "secret_password_free", out var pFree)
            || !NativeLibrary.TryGetExport(libGlib, "g_hash_table_new", out var pHashNew)
            || !NativeLibrary.TryGetExport(libGlib, "g_hash_table_insert", out var pHashInsert)
            || !NativeLibrary.TryGetExport(libGlib, "g_hash_table_unref", out var pHashUnref)
            || !NativeLibrary.TryGetExport(libGlib, "g_error_free", out var pErrorFree)
            || !NativeLibrary.TryGetExport(libGlib, "g_str_hash", out strHashFn)
            || !NativeLibrary.TryGetExport(libGlib, "g_str_equal", out strEqualFn))
            return;

        schemaNewV = (delegate* unmanaged[Cdecl]<nint, int, nint, nint>)pSchemaNewV;
        passwordStoreV = (delegate* unmanaged[Cdecl]<nint, nint, nint, nint, nint, nint, nint*, int>)pStoreV;
        passwordLookupV = (delegate* unmanaged[Cdecl]<nint, nint, nint, nint*, nint>)pLookupV;
        passwordClearV = (delegate* unmanaged[Cdecl]<nint, nint, nint, nint*, int>)pClearV;
        passwordFree = (delegate* unmanaged[Cdecl]<nint, void>)pFree;
        hashTableNew = (delegate* unmanaged[Cdecl]<nint, nint, nint>)pHashNew;
        hashTableInsert = (delegate* unmanaged[Cdecl]<nint, nint, nint, int>)pHashInsert;
        hashTableUnref = (delegate* unmanaged[Cdecl]<nint, void>)pHashUnref;
        errorFree = (delegate* unmanaged[Cdecl]<nint, void>)pErrorFree;

        attrServiceKey = Marshal.StringToCoTaskMemUTF8("service");
        attrAccountKey = Marshal.StringToCoTaskMemUTF8("account");
        collectionDefault = Marshal.StringToCoTaskMemUTF8("default");
        var schemaName = Marshal.StringToCoTaskMemUTF8("dev.opengrind.secret");
        var attrTypes = hashTableNew(strHashFn, strEqualFn);
        try
        {
            // SECRET_SCHEMA_ATTRIBUTE_STRING == 0
            hashTableInsert(attrTypes, attrServiceKey, 0);
            hashTableInsert(attrTypes, attrAccountKey, 0);
            schema = schemaNewV(schemaName, SecretSchemaNone, attrTypes);
        }
        finally
        {
            hashTableUnref(attrTypes);
            Marshal.FreeCoTaskMem(schemaName);
        }
        available = schema != 0;
    }

    public static bool IsAvailable => available;

    public static bool TryRead(string service, string account, out string? secret)
    {
        secret = null;
        if (!available) return false;
        var pService = Marshal.StringToCoTaskMemUTF8(service);
        var pAccount = Marshal.StringToCoTaskMemUTF8(account);
        var attrs = hashTableNew(strHashFn, strEqualFn);
        try
        {
            hashTableInsert(attrs, attrServiceKey, pService);
            hashTableInsert(attrs, attrAccountKey, pAccount);
            nint error = 0;
            var ptr = passwordLookupV(schema, attrs, 0, &error);
            if (error != 0)
            {
                errorFree(error);
                return false;
            }
            if (ptr == 0) return true;
            try { secret = Marshal.PtrToStringUTF8(ptr); }
            finally { passwordFree(ptr); }
            return true;
        }
        catch { return false; }
        finally
        {
            hashTableUnref(attrs);
            Marshal.FreeCoTaskMem(pService);
            Marshal.FreeCoTaskMem(pAccount);
        }
    }

    public static bool TryWrite(string secret, string service, string account, string label)
    {
        if (!available) return false;
        var pService = Marshal.StringToCoTaskMemUTF8(service);
        var pAccount = Marshal.StringToCoTaskMemUTF8(account);
        var pLabel = Marshal.StringToCoTaskMemUTF8(label);
        var pSecret = Marshal.StringToCoTaskMemUTF8(secret);
        var attrs = hashTableNew(strHashFn, strEqualFn);
        try
        {
            hashTableInsert(attrs, attrServiceKey, pService);
            hashTableInsert(attrs, attrAccountKey, pAccount);
            nint error = 0;
            var ok = passwordStoreV(schema, attrs, collectionDefault, pLabel, pSecret, 0, &error);
            if (error != 0)
            {
                errorFree(error);
                return false;
            }
            return ok != 0;
        }
        catch { return false; }
        finally
        {
            hashTableUnref(attrs);
            Marshal.FreeCoTaskMem(pService);
            Marshal.FreeCoTaskMem(pAccount);
            Marshal.FreeCoTaskMem(pLabel);
            Marshal.FreeCoTaskMem(pSecret);
        }
    }

    public static bool TryDelete(string service, string account)
    {
        if (!available) return false;
        var pService = Marshal.StringToCoTaskMemUTF8(service);
        var pAccount = Marshal.StringToCoTaskMemUTF8(account);
        var attrs = hashTableNew(strHashFn, strEqualFn);
        try
        {
            hashTableInsert(attrs, attrServiceKey, pService);
            hashTableInsert(attrs, attrAccountKey, pAccount);
            nint error = 0;
            _ = passwordClearV(schema, attrs, 0, &error);
            if (error != 0)
            {
                errorFree(error);
                return false;
            }
            return true;
        }
        catch { return false; }
        finally
        {
            hashTableUnref(attrs);
            Marshal.FreeCoTaskMem(pService);
            Marshal.FreeCoTaskMem(pAccount);
        }
    }
}

/// `ISecretBackend` backed by Linux Secret Service (`libsecret-1.so.0`) with `0600` file fallback.
public sealed class CredentialManagerSecretBackend : ISecretBackend
{
    private readonly FileSecretStore? overrideStore;

    public CredentialManagerSecretBackend() { }

    internal CredentialManagerSecretBackend(FileSecretStore overrideStore) => this.overrideStore = overrideStore;

    public string? Read(string service, string account) =>
        overrideStore is not null ? overrideStore.Read(service, account) : CredentialManager.Read(service, account);

    public void Write(string secret, string service, string account)
    {
        if (overrideStore is not null) overrideStore.Write(secret, service, account);
        else CredentialManager.Write(secret, service, account, "OpenGrind (API key)");
    }

    public void Delete(string service, string account)
    {
        if (overrideStore is not null) overrideStore.Delete(service, account);
        else CredentialManager.Delete(service, account);
    }
}

/// The signed-in account, backed by Linux Secret Service with `0600` file fallback.
public sealed class CredentialManagerAccountStore : IAccountStoring
{
    private const string Account = "github";
    private readonly FileSecretStore? overrideStore;

    public CredentialManagerAccountStore() { }

    internal CredentialManagerAccountStore(FileSecretStore overrideStore) => this.overrideStore = overrideStore;

    public CommunityClient.Account? Load()
    {
        try
        {
            var json = overrideStore is not null
                ? overrideStore.Read(CommunityClient.Account.AccountService, Account)
                : CredentialManager.Read(CommunityClient.Account.AccountService, Account);
            return json is not null ? CommunityClient.Account.FromJson(json) : null;
        }
        catch { return null; }
    }

    public void Save(CommunityClient.Account value)
    {
        if (overrideStore is not null)
        {
            overrideStore.Write(value.ToJson(), CommunityClient.Account.AccountService, Account);
            return;
        }
        CredentialManager.Write(value.ToJson(), CommunityClient.Account.AccountService, Account, "OpenGrind (sign-in)");
    }

    public void Delete()
    {
        try
        {
            if (overrideStore is not null) overrideStore.Delete(CommunityClient.Account.AccountService, Account);
            else CredentialManager.Delete(CommunityClient.Account.AccountService, Account);
        }
        catch { }
    }
}
