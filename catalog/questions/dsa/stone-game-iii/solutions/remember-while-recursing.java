class Solution {
    // null marks a pile not worked out yet.
    private Integer[] memo;

    public String stoneGameIii(int[] values) {
        memo = new Integer[values.length];
        int first = lead(values, 0);
        if (first > 0) return "Alice";
        if (first < 0) return "Bob";
        return "Tie";
    }

    // The most the player to move from pile i can finish ahead of the other.
    private int lead(int[] values, int i) {
        int n = values.length;
        if (i == n) return 0;
        if (memo[i] != null) return memo[i];
        int best = Integer.MIN_VALUE;
        int gain = 0;
        for (int take = 1; take <= 3 && i + take <= n; take++) {
            gain += values[i + take - 1];
            int after = i + take;  // where the other player starts
            int theirs = lead(values, after);  // how far ahead the other player finishes on the rest
            int result = gain - theirs;
            best = Math.max(best, result);
        }
        memo[i] = best;
        return best;
    }
}
