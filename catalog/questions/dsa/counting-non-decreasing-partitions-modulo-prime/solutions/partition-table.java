class Solution {
    public int countPartitions(int n, int k) {
        final long MOD = 1000000007L;
        // table[total][groups]: ways to split total into that many groups, sizes never decreasing
        long[][] table = new long[n + 1][k + 1];
        table[0][0] = 1;
        for (int total = 1; total <= n; total++) {
            for (int groups = 1; groups <= Math.min(total, k); groups++) {
                long startsWithOne = table[total - 1][groups - 1];  // drop the group of 1
                long allBigger = table[total - groups][groups];  // take 1 from every group
                long ways = (startsWithOne + allBigger) % MOD;
                table[total][groups] = ways;
            }
        }
        return (int) table[n][k];
    }
}
