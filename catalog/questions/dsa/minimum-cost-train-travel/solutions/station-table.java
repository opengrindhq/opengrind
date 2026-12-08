class Solution {
    public int minCost(int[][] price) {
        int n = price.length;
        int[] best = new int[n];
        for (int j = 1; j < n; j++) {
            best[j] = Integer.MAX_VALUE;
            for (int i = 0; i < j; i++) {
                best[j] = Math.min(best[j], best[i] + price[i][j]);
            }
        }
        return best[n - 1];
    }
}
