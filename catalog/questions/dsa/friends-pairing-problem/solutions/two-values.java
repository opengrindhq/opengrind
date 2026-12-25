class Solution {
    public int countPairings(int n) {
        final long MOD = 1000000007L;
        long prev = 1, cur = 1;  // counts for 0 and 1 friends
        for (int k = 2; k <= n; k++) {
            long partners = k - 1;  // who friend k could pair with
            long ways = (cur + partners * prev) % MOD;
            prev = cur;
            cur = ways;
        }
        return (int) cur;
    }
}
