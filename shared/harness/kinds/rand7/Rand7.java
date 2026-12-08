import java.util.Random;

/** Provides rand7 to the class that extends it; the harness seeds it for each test. */
class Rand7 {
    private static Random random = new Random(0);
    private static long limit = -1;
    private static long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private static RuntimeException overrun;

    /** Uniform in 1..7. */
    public static int rand7() {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called rand7 more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
        return random.nextInt(7) + 1;
    }
}
