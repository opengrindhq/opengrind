class Solution {
    public int stoneGameVii(int[] stones) {
        int n = stones.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stones[i];
        long[] gap = new long[n];
        for (int length = 2; length <= n; length++) {
            long[] filled = new long[n - length + 1];
            for (int i = 0; i + length <= n; i++) {
                int j = i + length - 1;
                long takeLeft = (prefix[j + 1] - prefix[i + 1]) - gap[i + 1];
                long takeRight = (prefix[j] - prefix[i]) - gap[i];
                filled[i] = Math.max(takeLeft, takeRight);
            }
            gap = filled;
        }
        return (int) gap[0];
    }
}
