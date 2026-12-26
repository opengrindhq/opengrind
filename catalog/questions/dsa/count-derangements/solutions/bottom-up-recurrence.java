class Solution {
    public int countDerangements(int n) {
        final long MOD = 1000000007L;
        // Zero items have one derangement and one item has none; each step needs only the two counts before it.
        long prev2 = 1, prev1 = 0;
        for (int k = 2; k <= n; k++) {
            int places = k - 1;  // item k can take any place but its own
            long both = (prev1 + prev2) % MOD;
            long next = places * both % MOD;
            prev2 = prev1;
            prev1 = next;
        }
        return (int) prev1;
    }
}
