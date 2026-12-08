class Solution {
    public int maxDeleteOperations(String s) {
        int n = s.length();
        int[] dp = new int[n + 1];
        int[] prev = new int[n + 1];
        int[] cur = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            Arrays.fill(cur, 0);
            for (int j = i + 1; j < n; j++) {
                if (s.charAt(j) == s.charAt(i)) cur[j] = prev[j + 1] + 1;
            }
            int best = 0;
            for (int len = 1; len <= (n - i) / 2; len++) {
                if (cur[i + len] >= len) best = Math.max(best, dp[i + len]);
            }
            dp[i] = best + 1;
            int[] spare = prev;
            prev = cur;
            cur = spare;
        }
        return dp[0];
    }
}
