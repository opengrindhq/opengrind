class Solution {
    public int maxSum(int n) {
        int[] best = new int[n + 1];
        for (int v = 1; v <= n; v++) {
            best[v] = Math.max(v, best[v / 2] + best[v / 3] + best[v / 4]);
        }
        return best[n];
    }
}
