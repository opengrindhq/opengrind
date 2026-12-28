class Solution {
    private static final long MOD = 1_000_000_007L;

    public int numberOfWays(String s, String t, long k) {
        int n = s.length();
        String doubled = s + s;
        if (!doubled.contains(t)) {
            return 0;
        }
        long period = doubled.indexOf(s, 1);
        long copies = n / period;
        long same = s.equals(t) ? 1 : 0;
        // After each move: ways to stand on the start, and ways to stand on one fixed other rotation.
        long start = 1, other = 0;
        for (long i = 0; i < k; i++) {
            long nextStart = (n - 1) * other % MOD;
            long nextOther = (start + (n - 2) * other) % MOD;
            start = nextStart;
            other = nextOther;
        }
        return (int) ((same * start + (copies - same) * other) % MOD);
    }
}
