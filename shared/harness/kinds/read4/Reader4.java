/** Provides read4 to the class that extends it; the harness sets the file's text for each test. */
class Reader4 {
    private static String file = "";
    private static int at;
    private static long limit = -1;
    private static long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private static RuntimeException overrun;

    /** Copies the next (up to) four characters of the file into buf4 and returns how many. */
    public static int read4(char[] buf4) {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called read4 more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
        int n = Math.min(4, file.length() - at);
        for (int i = 0; i < n; i++) buf4[i] = file.charAt(at + i);
        at += n;
        return n;
    }
}
