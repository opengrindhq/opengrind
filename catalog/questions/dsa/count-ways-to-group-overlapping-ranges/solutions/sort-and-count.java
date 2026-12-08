class Solution {
    public int countWays(int[][] ranges) {
        final long MOD = 1_000_000_007L;
        int[][] sorted = ranges.clone();
        Arrays.sort(sorted, (x, y) -> Integer.compare(x[0], y[0]));
        long ways = 1, reach = -1;
        for (int[] range : sorted) {
            if (range[0] > reach) {
                ways = ways * 2 % MOD;
            }
            reach = Math.max(reach, range[1]);
        }
        return (int) ways;
    }
}
