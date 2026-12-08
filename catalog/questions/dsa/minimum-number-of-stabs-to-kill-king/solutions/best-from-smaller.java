class Solution {
    public int minStabs(int n) {
        int[] best = new int[n + 1];
        for (int h = 1; h <= n; h++) {
            best[h] = 1 + best[h - 1];
            for (int d = 2; d * d <= h; d++) {
                if (h % d == 0) best[h] = Math.min(best[h], 1 + best[h / d]);
            }
        }
        return best[n];
    }
}
