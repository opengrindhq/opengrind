/** Provides guess to the class that extends it; the harness sets the picked number for each test. */
class GuessGame {
    private static int pick;
    private static long limit = -1;
    private static long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private static RuntimeException overrun;

    /** -1 if num is higher than the pick, 1 if lower, 0 if equal. */
    public static int guess(int num) {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called guess more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
        return num > pick ? -1 : num < pick ? 1 : 0;
    }
}
