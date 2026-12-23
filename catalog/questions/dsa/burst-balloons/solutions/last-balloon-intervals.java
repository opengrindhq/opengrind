class Solution {
    public int maxCoins(int[] nums) {
        // Pad both ends with a 1. Those two balloons never burst.
        int size = nums.length + 2;
        long[] values = new long[size];
        values[0] = 1;
        values[size - 1] = 1;
        for (int i = 0; i < nums.length; i++) {
            values[i + 1] = nums[i];
        }
        // best[l][r]: the most coins from every balloon strictly between l and r, with l and r kept.
        long[][] best = new long[size][size];
        // byRight[r][l] is best[l][r], so the column for r can be read like a row.
        long[][] byRight = new long[size][size];
        for (int length = 2; length < size; length++) {
            for (int left = 0; left + length < size; left++) {
                int right = left + length;
                long outer = values[left] * values[right];
                long top = 0;
                for (int mid = left + 1; mid < right; mid++) {
                    long before = best[left][mid];
                    long after = byRight[right][mid];
                    long burst = outer * values[mid];
                    long coins = before + burst + after;
                    top = Math.max(top, coins);
                }
                best[left][right] = top;
                byRight[right][left] = top;
            }
        }
        return (int) best[0][size - 1];
    }
}
