class Solution {
    public int maxRiders(int[] low, int[] high) {
        int n = low.length;
        int[] diff = new int[n + 1];
        for (int i = 0; i < n; i++) {
            if (low[i] > n - 1) continue;
            diff[low[i]]++;
            diff[Math.min(high[i], n - 1) + 1]--;
        }
        int cover = 0, best = 0;
        for (int v = 0; v < n; v++) {
            cover += diff[v];
            if (cover >= v + 1) best = v + 1;
        }
        return best;
    }
}
