class Solution {
    public int minSumAfterRemoval(int[] values, int m) {
        int total = 0;
        for (int v : values) total += v;
        int window = 0;
        for (int i = 0; i < m; i++) window += values[i];
        int best = window;
        for (int i = m; i < values.length; i++) {
            window += values[i] - values[i - m];
            best = Math.max(best, window);
        }
        return total - best;
    }
}
