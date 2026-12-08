class Solution {
    public int peopleAwareOfSecret(int n, int delay, int forget) {
        final long MOD = 1_000_000_007L;
        long[] learned = new long[n + 1];
        long[] prefix = new long[n + 1];
        learned[1] = 1;
        prefix[1] = 1;
        for (int day = 2; day <= n; day++) {
            if (day - delay >= 1) {
                learned[day] = (prefix[day - delay] - prefix[Math.max(0, day - forget)] + MOD) % MOD;
            }
            prefix[day] = (prefix[day - 1] + learned[day]) % MOD;
        }
        return (int) ((prefix[n] - prefix[Math.max(0, n - forget)] + MOD) % MOD);
    }
}
