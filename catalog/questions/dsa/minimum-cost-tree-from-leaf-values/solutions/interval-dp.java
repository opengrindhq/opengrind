class Solution {
    public int mctFromLeafValues(int[] arr) {
        int n = arr.length;
        // largest[i][j]: the largest leaf at positions i through j.
        int[][] largest = new int[n][n];
        for (int i = 0; i < n; i++) {
            int top = 0;
            for (int j = i; j < n; j++) {
                top = Math.max(top, arr[j]);
                largest[i][j] = top;
            }
        }
        // best[i][j]: the cheapest tree over the same leaves. One leaf alone costs 0.
        int[][] best = new int[n][n];
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length <= n; i++) {
                int j = i + length - 1;
                int cheapest = Integer.MAX_VALUE;
                for (int k = i; k < j; k++) {
                    // The last join puts leaves i to k on the left and k + 1 to j on the right.
                    int before = best[i][k];
                    int after = best[k + 1][j];
                    int left = largest[i][k];
                    int right = largest[k + 1][j];
                    int join = left * right;
                    int total = before + after + join;
                    cheapest = Math.min(cheapest, total);
                }
                best[i][j] = cheapest;
            }
        }
        return best[0][n - 1];
    }
}
