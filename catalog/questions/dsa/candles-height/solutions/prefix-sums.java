class Solution {
    public int candlesHeight(int n, int k, int[][] queries) {
        int[] diff = new int[n + 2];
        for (int[] q : queries) {
            int left = q[0], past = q[1] + 1;
            diff[left]++;
            diff[past]--;
        }
        int above = k + 1;
        int[] heights = new int[n + 1];
        // atK[i] and atK1[i] count candles 1..i whose height is k or k+1.
        int[] atK = new int[n + 1];
        int[] atK1 = new int[n + 1];
        int height = 0;
        for (int i = 1; i <= n; i++) {
            height += diff[i];
            heights[i] = height;
            atK[i] = atK[i - 1] + (height == k ? 1 : 0);
            atK1[i] = atK1[i - 1] + (height == above ? 1 : 0);
        }
        int total = atK[n];
        int best = 0;
        for (int[] q : queries) {
            int left = q[0], right = q[1];
            int insideK = atK[right] - atK[left - 1];
            int insideK1 = atK1[right] - atK1[left - 1];
            int count = total - insideK + insideK1;
            best = Math.max(best, count);
        }
        return best;
    }
}
