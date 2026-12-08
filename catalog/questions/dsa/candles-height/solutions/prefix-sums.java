class Solution {
    public int candlesHeight(int n, int k, int[][] queries) {
        int[] diff = new int[n + 2];
        for (int[] q : queries) {
            diff[q[0]]++;
            diff[q[1] + 1]--;
        }
        int[] atK = new int[n + 1];
        int[] atK1 = new int[n + 1];
        int height = 0;
        for (int i = 1; i <= n; i++) {
            height += diff[i];
            atK[i] = atK[i - 1] + (height == k ? 1 : 0);
            atK1[i] = atK1[i - 1] + (height == k + 1 ? 1 : 0);
        }
        int best = 0;
        for (int[] q : queries) {
            int insideK = atK[q[1]] - atK[q[0] - 1];
            int insideK1 = atK1[q[1]] - atK1[q[0] - 1];
            best = Math.max(best, atK[n] - insideK + insideK1);
        }
        return best;
    }
}
