class Solution {
    public int peopleAwareOfSecret(int n, int delay, int forget) {
        final long MOD = 1_000_000_007L;
        // learned[day]: new people that day. prefix[day]: people who have heard it on any day up to this one.
        long[] learned = new long[n + 1];
        long[] prefix = new long[n + 1];
        learned[1] = 1;
        prefix[1] = 1;
        for (int day = 2; day <= n; day++) {
            if (day - delay >= 1) {
                // Those who heard it at least `delay` days ago, less those who have forgotten it by today.
                long ready = prefix[day - delay];
                long forgotten = prefix[Math.max(0, day - forget)];
                learned[day] = (ready - forgotten + MOD) % MOD;
            }
            prefix[day] = (prefix[day - 1] + learned[day]) % MOD;
        }
        long forgotten = prefix[Math.max(0, n - forget)];
        long known = (prefix[n] - forgotten + MOD) % MOD;
        return (int) known;
    }
}
