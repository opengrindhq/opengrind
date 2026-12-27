class Solution {
    public int kthSmallest(int[][] mat, int k) {
        int[] sums = {0};
        for (int[] row : mat) {
            int[] merged = new int[sums.length * row.length];
            int t = 0;
            for (int s : sums) {
                for (int x : row) merged[t++] = s + x;
            }
            Arrays.sort(merged);
            // Only the k smallest sums so far can lead to the k smallest overall, so keep just those.
            sums = Arrays.copyOf(merged, Math.min(k, merged.length));
        }
        return sums[k - 1];
    }
}
