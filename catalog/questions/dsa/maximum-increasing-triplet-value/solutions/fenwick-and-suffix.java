class Solution {
    public long maximumIncreasingTripletValue(long[] nums) {
        int n = nums.length;
        long NEG = Long.MIN_VALUE;
        long[] values = nums.clone();
        Arrays.sort(values);
        int m = 0;
        for (int i = 0; i < n; i++) {
            if (m == 0 || values[m - 1] != values[i]) values[m++] = values[i];
        }
        // Fenwick tree over value ranks; a prefix query gives the largest earlier value below nums[j].
        long[] tree = new long[m + 1];
        Arrays.fill(tree, NEG);
        long[] suffix = new long[n + 1];
        suffix[n] = NEG;
        for (int k = n - 1; k >= 0; k--) suffix[k] = Math.max(suffix[k + 1], nums[k]);
        long best = NEG;
        for (int j = 0; j < n; j++) {
            int r = Arrays.binarySearch(values, 0, m, nums[j]) + 1;
            long left = NEG;
            for (int p = r - 1; p > 0; p -= p & -p) left = Math.max(left, tree[p]);
            long right = suffix[j + 1];
            if (left != NEG && right > nums[j]) best = Math.max(best, left - nums[j] + right);
            for (int p = r; p <= m; p += p & -p) tree[p] = Math.max(tree[p], nums[j]);
        }
        return best;
    }
}
