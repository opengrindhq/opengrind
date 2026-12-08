class Solution {
    public int maxSumOfLengthK(int[] nums, int k) {
        int n = nums.length;
        if (k > n) return -1;
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        int[] vals = new int[n];
        int m = 0;
        for (int v : sorted) {
            if (m == 0 || vals[m - 1] != v) vals[m++] = v;
        }
        final int NEG = Integer.MIN_VALUE;
        int[][] trees = new int[k + 1][m + 1];
        for (int l = 1; l <= k; l++) Arrays.fill(trees[l], NEG);
        for (int x : nums) {
            int r = Arrays.binarySearch(vals, 0, m, x) + 1;
            for (int l = k; l >= 1; l--) {
                int val;
                if (l == 1) {
                    val = x;
                } else {
                    int prev = query(trees[l - 1], r, NEG);
                    if (prev == NEG) continue;
                    val = prev + x;
                }
                update(trees[l], m, r, val);
            }
        }
        int ans = query(trees[k], m, NEG);
        return ans == NEG ? -1 : ans;
    }

    private static int query(int[] tree, int i, int neg) {
        int best = neg;
        for (; i > 0; i -= i & -i) best = Math.max(best, tree[i]);
        return best;
    }

    private static void update(int[] tree, int m, int i, int val) {
        for (; i <= m; i += i & -i) tree[i] = Math.max(tree[i], val);
    }
}
