class Solution {
    public int countDerangements(int n) {
        final long MOD = 1000000007L;
        // Zero items have one derangement and one item has none; each step needs only the two values before it.
        long prev2 = 1, prev1 = 0;
        for (int k = 2; k <= n; k++) {
            long next = (k - 1) * ((prev1 + prev2) % MOD) % MOD;
            prev2 = prev1;
            prev1 = next;
        }
        return (int) prev1;
    }
}
