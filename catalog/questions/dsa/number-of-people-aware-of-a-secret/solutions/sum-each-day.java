class Solution {
    public int peopleAwareOfSecret(int n, int delay, int forget) {
        final long MOD = 1_000_000_007L;
        // learned[day]: people who first hear the secret that day.
        long[] learned = new long[n + 1];
        learned[1] = 1;
        for (int day = 2; day <= n; day++) {
            // The groups telling today heard it on the days from first to last.
            int first = Math.max(1, day - forget + 1);
            int last = day - delay;
            long tellers = 0;
            for (int heard = first; heard <= last; heard++) {
                tellers += learned[heard];
            }
            learned[day] = tellers % MOD;
        }
        // Still holding it once day n has ended: the groups that heard it on the last `forget` days.
        long known = 0;
        for (int heard = Math.max(1, n - forget + 1); heard <= n; heard++) {
            known += learned[heard];
        }
        return (int) (known % MOD);
    }
}
