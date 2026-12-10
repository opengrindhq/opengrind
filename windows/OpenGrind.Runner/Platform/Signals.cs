namespace OpenGrind.Runner;

/// The POSIX signal numbers the shared code explains a crash by (`CrashDiagnostics`). Windows has no signals: a process ends with
/// an exit code, and a crash's code is an NTSTATUS. `FromExitCode` turns the crashes into the signal a Mac process would have died
/// of, so one explanation serves both apps.
internal static class Signals
{
    public const int SIGILL = 4, SIGTRAP = 5, SIGABRT = 6, SIGFPE = 8, SIGKILL = 9, SIGBUS = 10, SIGSEGV = 11, SIGXCPU = 24, SIGXFSZ = 25;
    /// Not a POSIX signal: Windows ends a program whose stack ran out with STATUS_STACK_OVERFLOW, which a Mac reports as SIGSEGV.
    public const int StackOverflow = 1000;

    /// What `strsignal` says for the signals above.
    public static string Name(int signal) => signal switch
    {
        SIGILL => "Illegal instruction",
        SIGTRAP => "Trace/BPT trap",
        SIGABRT => "Abort trap",
        SIGFPE => "Floating point exception",
        SIGKILL => "Killed",
        SIGBUS => "Bus error",
        SIGSEGV => "Segmentation fault",
        SIGXCPU => "Cputime limit exceeded",
        SIGXFSZ => "Filesize limit exceeded",
        StackOverflow => "Stack overflow",
        _ => $"Unknown signal {signal}",
    };

    /// Normalizes a raw host POSIX signal to OpenGrind's canonical signal constants (Linux SIGBUS is 7, SIGUSR1 is 10; canonical SIGBUS is 10, SIGUSR1 is 30).
    public static int FromPosixSignal(int raw) => OperatingSystem.IsLinux() ? raw switch
    {
        7 => SIGBUS,
        10 => 30,
        _ => raw,
    } : raw;

    /// The signal a Windows exit code stands for, or null for a plain exit.
    public static int? FromExitCode(uint code) => code switch
    {
        0xC0000005 => SIGSEGV,   // STATUS_ACCESS_VIOLATION
        0xC00000FD => StackOverflow,   // STATUS_STACK_OVERFLOW
        0xC0000006 => SIGBUS,    // STATUS_IN_PAGE_ERROR
        0x80000002 => SIGBUS,    // STATUS_DATATYPE_MISALIGNMENT
        0xC000008C => SIGSEGV,   // STATUS_ARRAY_BOUNDS_EXCEEDED
        0xC0000094 => SIGFPE,    // STATUS_INTEGER_DIVIDE_BY_ZERO
        0xC0000095 => SIGFPE,    // STATUS_INTEGER_OVERFLOW
        0xC000008E or 0xC000008F or 0xC0000090 or 0xC0000091 or 0xC0000092 or 0xC0000093 => SIGFPE, // the float exceptions
        0xC000001D or 0xC0000096 => SIGILL,   // STATUS_ILLEGAL_INSTRUCTION, STATUS_PRIVILEGED_INSTRUCTION
        0x80000003 => SIGTRAP,   // STATUS_BREAKPOINT: __builtin_trap
        0xC0000409 => SIGABRT,   // STATUS_STACK_BUFFER_OVERRUN: abort() and every __fastfail
        0xC0000417 => SIGABRT,   // STATUS_INVALID_CRUNTIME_PARAMETER
        0xC0000374 => SIGSEGV,   // STATUS_HEAP_CORRUPTION
        0xC0000017 => SIGKILL,   // STATUS_NO_MEMORY
        // The Job Object's CPU time ran out: the system ends every process in the job with this code.
        0xC0000044 => SIGXCPU,   // STATUS_QUOTA_EXCEEDED
        _ => null,
    };
}
