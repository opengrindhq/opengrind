class Solution {
    public int maxYSum(int[] x, int[] y) {
        int n = x.length;
        Integer best = null; // no allowed triple seen yet
        for (int i = 0; i < n - 2; i++) {
            for (int j = i + 1; j < n - 1; j++) {
                for (int k = j + 1; k < n; k++) {
                    int total = y[i] + y[j] + y[k];
                    boolean distinct = x[i] != x[j] && x[i] != x[k] && x[j] != x[k];
                    if (distinct && (best == null || total > best)) best = total;
                }
            }
        }
        return best == null ? -1 : best;
    }
}
