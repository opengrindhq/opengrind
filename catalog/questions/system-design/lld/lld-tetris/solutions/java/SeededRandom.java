/** The same numbers from the same seed, in every language: state = (state * 1103515245 + 12345) mod 2^31. */
class SeededRandom {
    private long state;

    SeededRandom(long seed) {
        state = seed;
    }

    int below(int bound) {
        state = (state * 1103515245L + 12345L) % 2147483648L;
        return (int) (state % bound);
    }
}
