class Solution {
    private static final long MOD = 1000000007L;

    // What `count` copies of `copy` add up to.
    private long addUp(long copy, long count) {
        if (count == 0) return 0;
        long spare = (count & 1) == 1 ? copy : 0; // an odd count leaves one copy with no partner
        long doubled = (copy << 1) % MOD; // what every pair is worth
        long pairs = count >> 1;
        long rest = addUp(doubled, pairs);
        long total = (rest + spare) % MOD;
        return total;
    }

    public int multiplyMod(int m, int n) {
        return (int) addUp(m % MOD, n);
    }
}
