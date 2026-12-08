class Solution {
    public String stoneGameIii(int[] values) {
        int n = values.length;
        // rest[i] is the total of the piles from i to the end.
        long[] rest = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) rest[i] = rest[i + 1] + values[i];
        // lead[i] is how far ahead the player to move can finish from pile i onward.
        long[] lead = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            long best = Long.MIN_VALUE;
            for (int take = 1; take <= 3 && i + take <= n; take++) {
                best = Math.max(best, rest[i] - rest[i + take] - lead[i + take]);
            }
            lead[i] = best;
        }
        if (lead[0] > 0) return "Alice";
        if (lead[0] < 0) return "Bob";
        return "Tie";
    }
}
