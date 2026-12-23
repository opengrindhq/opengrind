import java.util.Arrays;

class Solution {
    public int maxSatisfaction(int[] satisfaction) {
        Arrays.sort(satisfaction);
        int n = satisfaction.length;
        int unreachable = Integer.MIN_VALUE;
        // dp[t]: the best score for exactly t of the dishes seen so far.
        int[] dp = new int[n + 1];
        Arrays.fill(dp, unreachable);
        dp[0] = 0;
        for (int score : satisfaction) {
            for (int t = n; t > 0; t--) {
                int before = dp[t - 1];
                int without = dp[t];
                if (before != unreachable) {
                    int gain = t * score;
                    int val = before + gain;
                    if (val > without) {
                        dp[t] = val;
                    }
                }
            }
        }
        int best = 0;
        for (int val : dp) {
            best = Math.max(best, val);
        }
        return best;
    }
}
