class Solution {
    public int minRemainingLength(int[] nums) {
        int n = nums.length;
        boolean[][] rem = new boolean[n + 1][n + 1];
        boolean[][] g = new boolean[n + 1][n + 1];
        for (int l = 0; l <= n; l++) rem[l][l] = true;
        for (int len = 3; len <= n; len++) {
            for (int l = 0; l + len <= n; l++) {
                int r = l + len;
                int a = nums[l], b = nums[r - 1];
                boolean ok = false;
                for (int m = l + 1; m < r - 1 && !ok; m++)
                    ok = 2 * nums[m] == a + b && rem[l + 1][m] && rem[m + 1][r - 1];
                g[l][r] = ok;
            }
            for (int l = 0; l + len <= n; l++) {
                int r = l + len;
                boolean ok = false;
                for (int p = l + 3; p <= r && !ok; p++)
                    ok = g[l][p] && rem[p][r];
                rem[l][r] = ok;
            }
        }
        int[] kept = new int[n + 1];
        for (int i = 1; i <= n; i++) {
            kept[i] = kept[i - 1] + 1;
            for (int j = 0; j < i; j++)
                if (rem[j][i]) kept[i] = Math.min(kept[i], kept[j]);
        }
        return kept[n];
    }
}
