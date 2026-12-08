class Solution {
    public int countPairings(int n) {
        final long MOD = 1000000007L;
        long prev = 1, cur = 1;
        for (int k = 2; k <= n; k++) {
            long next = (cur + (long) (k - 1) * prev) % MOD;
            prev = cur;
            cur = next;
        }
        return (int) cur;
    }
}
