class Solution {
    public int kthSmallest(int[][] mat, int k) {
        int[] sums = {0};
        for (int[] row : mat) {
            int[] next = new int[sums.length * row.length];
            int t = 0;
            for (int s : sums) {
                for (int x : row) next[t++] = s + x;
            }
            Arrays.sort(next);
            // Only the k smallest sums so far can lead to the k smallest overall, so keep just those.
            sums = Arrays.copyOf(next, Math.min(k, next.length));
        }
        return sums[k - 1];
    }
}
