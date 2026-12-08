using System.Runtime.InteropServices;
using System.Text;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The Windows Credential Manager, where the Mac uses the Keychain: one generic credential per secret, named `<service>/<account>` with the
/// account as its user name, kept for this Windows user on this PC. The API keys and the signed-in account live here (`Secrets` makes the stores).
public static class CredentialManager
{
    private const uint TypeGeneric = 1;
    private const uint PersistLocalMachine = 2;
    private const int ErrorNotFound = 1168;

    [StructLayout(LayoutKind.Sequential)]
    private struct Credential
    {
        public uint Flags;
        public uint Type;
        public IntPtr TargetName;
        public IntPtr Comment;
        public long LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        public IntPtr TargetAlias;
        public IntPtr UserName;
    }

    [DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredRead(string target, uint type, uint reserved, out IntPtr credential);

    [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredWrite(ref Credential credential, uint flags);

    [DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CredDelete(string target, uint type, uint reserved);

    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern void CredFree(IntPtr buffer);

    private static string Target(string service, string account) => $"{service}/{account}";

    /// The secret, or null when there is none.
    public static string? Read(string service, string account)
    {
        if (!CredRead(Target(service, account), TypeGeneric, 0, out var pointer))
        {
            var error = Marshal.GetLastWin32Error();
            if (error == ErrorNotFound) return null;
            throw new APIKeyStoreError.Keychain("read", error, new System.ComponentModel.Win32Exception(error).Message);
        }
        try
        {
            var credential = Marshal.PtrToStructure<Credential>(pointer);
            if (credential.CredentialBlob == IntPtr.Zero || credential.CredentialBlobSize == 0) return "";
            var bytes = new byte[credential.CredentialBlobSize];
            Marshal.Copy(credential.CredentialBlob, bytes, 0, bytes.Length);
            return Encoding.UTF8.GetString(bytes);
        }
        finally { CredFree(pointer); }
    }

    /// Creates or replaces the secret.
    public static void Write(string secret, string service, string account, string label)
    {
        var bytes = Encoding.UTF8.GetBytes(secret);
        var blob = Marshal.AllocHGlobal(Math.Max(1, bytes.Length));
        var target = Marshal.StringToHGlobalUni(Target(service, account));
        var user = Marshal.StringToHGlobalUni(account);
        var comment = Marshal.StringToHGlobalUni(label);
        try
        {
            Marshal.Copy(bytes, 0, blob, bytes.Length);
            var credential = new Credential
            {
                Type = TypeGeneric, TargetName = target, Comment = comment, CredentialBlobSize = (uint)bytes.Length, CredentialBlob = blob,
                Persist = PersistLocalMachine, UserName = user,
            };
            if (!CredWrite(ref credential, 0))
            {
                var error = Marshal.GetLastWin32Error();
                throw new APIKeyStoreError.Keychain("save", error, new System.ComponentModel.Win32Exception(error).Message);
            }
        }
        finally
        {
            Marshal.FreeHGlobal(blob);
            Marshal.FreeHGlobal(target);
            Marshal.FreeHGlobal(user);
            Marshal.FreeHGlobal(comment);
        }
    }

    /// Removes the secret; removing a missing one is not an error.
    public static void Delete(string service, string account)
    {
        if (CredDelete(Target(service, account), TypeGeneric, 0)) return;
        var error = Marshal.GetLastWin32Error();
        if (error == ErrorNotFound) return;
        throw new APIKeyStoreError.Keychain("delete", error, new System.ComponentModel.Win32Exception(error).Message);
    }
}

/// `SecretBackend` on the Credential Manager. Unlike the Mac's Keychain it never asks the person for anything when a key is read, so a
/// presence check reads the key to mask it.
public sealed class CredentialManagerSecretBackend : ISecretBackend
{
    public string? Read(string service, string account) => CredentialManager.Read(service, account);

    public void Write(string secret, string service, string account) => CredentialManager.Write(secret, service, account, "OpenGrind (API key)");

    public void Delete(string service, string account) => CredentialManager.Delete(service, account);
}

/// The signed-in account, in the Credential Manager (`AccountKeychain`).
public sealed class CredentialManagerAccountStore : IAccountStoring
{
    private const string Account = "github";

    public CommunityClient.Account? Load()
    {
        try { return CredentialManager.Read(CommunityClient.Account.AccountService, Account) is { } json ? CommunityClient.Account.FromJson(json) : null; }
        catch { return null; }
    }

    public void Save(CommunityClient.Account value)
    {
        CredentialManager.Delete(CommunityClient.Account.AccountService, Account);
        CredentialManager.Write(value.ToJson(), CommunityClient.Account.AccountService, Account, "OpenGrind (sign-in)");
    }

    public void Delete()
    {
        try { CredentialManager.Delete(CommunityClient.Account.AccountService, Account); } catch { }
    }
}
