import java.util.Arrays;

class Solution {
    private long[] prefix;
    private long[][] memo;

    public int stoneGameV(int[] stoneValue) {
        int n = stoneValue.length;
        prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stoneValue[i];
        memo = new long[n][n];
        for (long[] row : memo) Arrays.fill(row, -1);
        return (int) solve(0, n - 1);
    }

    // The most Alice can still score when stones l to r are left.
    private long solve(int l, int r) {
        if (l == r) return 0;
        if (memo[l][r] == -1) {
            long most = 0;
            for (int k = l; k < r; k++) {
                // Cut after stone k.
                long left = prefix[k + 1] - prefix[l];
                long right = prefix[r + 1] - prefix[k + 1];
                long leftLater = solve(l, k);
                long rightLater = solve(k + 1, r);
                long option;
                if (left < right) {
                    option = left + leftLater;
                } else if (left > right) {
                    option = right + rightLater;
                } else {
                    option = Math.max(left + leftLater, right + rightLater);
                }
                most = Math.max(most, option);
            }
            memo[l][r] = most;
        }
        return memo[l][r];
    }
}
