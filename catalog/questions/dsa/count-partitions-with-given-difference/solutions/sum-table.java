class Solution {
    public int countPartitions(int[] arr, int diff) {
        final long MOD = 1000000007L;
        int total = 0;
        for (int value : arr) total += value;
        if ((total + diff) % 2 != 0 || diff > total) return 0;
        int target = (total + diff) / 2;
        long[] ways = new long[target + 1];
        ways[0] = 1;
        for (int value : arr) {
            for (int s = target; s >= value; s--)
                ways[s] = (ways[s] + ways[s - value]) % MOD;
        }
        return (int) ways[target];
    }
}
