class Solution {
    public int countWays(int[][] ranges) {
        final long MOD = 1_000_000_007L;
        int[][] ordered = ranges.clone();
        Arrays.sort(ordered, (x, y) -> Integer.compare(x[0], y[0]));
        long ways = 1;
        int reach = -1;  // the largest end seen in the current cluster
        for (int[] range : ordered) {
            int start = range[0], end = range[1];
            if (start > reach) {
                ways = ways * 2 % MOD;
            }
            reach = Math.max(reach, end);
        }
        return (int) ways;
    }
}
