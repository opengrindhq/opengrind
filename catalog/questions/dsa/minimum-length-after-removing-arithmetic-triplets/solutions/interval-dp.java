class Solution {
    public int minRemainingLength(int[] nums) {
        int n = nums.length;
        // A stretch [l][r] is the values at places l to r - 1. It is empty when l == r.
        // clears[l][r]: the whole stretch can be deleted. An empty stretch always can.
        // triple[l][r]: the stretch clears with its first and last value in the same triple.
        boolean[][] clears = new boolean[n + 1][n + 1];
        boolean[][] triple = new boolean[n + 1][n + 1];
        for (int l = 0; l <= n; l++) clears[l][l] = true;
        for (int length = 3; length <= n; length++) {
            for (int l = 0; l + length <= n; l++) {
                int r = l + length;
                int first = nums[l], last = nums[r - 1];
                for (int m = l + 1; m < r - 1; m++) {
                    if (2 * nums[m] == first + last) {
                        boolean emptied = clears[l + 1][m] && clears[m + 1][r - 1]; // both gaps go before the triple
                        if (emptied) {
                            triple[l][r] = true;
                            break;
                        }
                    }
                }
            }
            for (int l = 0; l + length <= n; l++) {
                int r = l + length;
                for (int p = l + 3; p <= r; p++) {
                    if (triple[l][p] && clears[p][r]) { // the first value's triple, then the rest
                        clears[l][r] = true;
                        break;
                    }
                }
            }
        }
        // kept[i]: the fewest values left from the first i.
        int[] kept = new int[n + 1];
        for (int i = 1; i <= n; i++) {
            kept[i] = kept[i - 1] + 1; // the value at place i - 1 stays
            for (int j = 0; j < i; j++) {
                if (clears[j][i]) kept[i] = Math.min(kept[i], kept[j]);
            }
        }
        return kept[n];
    }
}
