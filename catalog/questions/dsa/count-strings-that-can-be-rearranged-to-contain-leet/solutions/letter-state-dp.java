class Solution {
    private static final long MOD = 1000000007L;

    public int stringCount(int n) {
        // now[e][seen]: strings with e copies of e (2 means two or more).
        // seen is 0 for no l and no t, 1 for l, 2 for t, 3 for both.
        long[][] now = new long[3][4];
        now[0][0] = 1; // the empty string
        for (int letter = 1; letter <= n; letter++) {
            long[][] before = now;
            now = new long[3][4];
            for (int e = 0; e < 3; e++) {
                for (int seen = 0; seen < 4; seen++) {
                    long ways = before[e][seen];
                    now[e][seen] += 23 * ways;              // any letter but l, e and t
                    now[e][seen | 1] += ways;               // an l
                    now[e][seen | 2] += ways;               // a t
                    now[Math.min(2, e + 1)][seen] += ways;  // an e
                }
            }
            for (long[] line : now) {
                for (int seen = 0; seen < 4; seen++) line[seen] %= MOD;
            }
        }
        return (int) now[2][3];
    }
}
