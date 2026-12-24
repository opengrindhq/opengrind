class Solution {
    public int strangePrinter(String s) {
        return solve(s, 0, s.length() - 1);
    }

    // The fewest turns that leave s[i..j] on the strip.
    private int solve(String s, int i, int j) {
        if (i > j) return 0;
        int rest = solve(s, i + 1, j);
        int alone = 1 + rest;  // print s[i] in its own turn
        int best = alone;
        for (int k = i + 1; k <= j; k++) {
            if (s.charAt(k) == s.charAt(i)) {
                // The turn that prints s[k] starts early enough to print s[i] too.
                int between = solve(s, i + 1, k - 1);
                int onward = solve(s, k, j);
                int shared = between + onward;
                best = Math.min(best, shared);
            }
        }
        return best;
    }
}
