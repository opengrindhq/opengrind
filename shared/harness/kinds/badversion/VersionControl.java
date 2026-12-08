/** Provides isBadVersion to the class that extends it; the harness sets the first bad version for each test. */
class VersionControl {
    private static int bad;
    private static long limit = -1;
    private static long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private static RuntimeException overrun;

    public static boolean isBadVersion(int version) {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called isBadVersion more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
        return version >= bad;
    }
}
