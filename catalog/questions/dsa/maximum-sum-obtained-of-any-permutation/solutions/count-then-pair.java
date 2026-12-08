class Solution {
    public int maxSumRangeQuery(int[] nums, int[][] requests) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        long[] change = new long[n + 1];
        for (int[] request : requests) {
            change[request[0]] += 1;
            change[request[1] + 1] -= 1;
        }
        long[] counts = new long[n];
        long running = 0;
        for (int i = 0; i < n; i++) {
            running += change[i];
            counts[i] = running;
        }
        Arrays.sort(counts);
        int[] values = nums.clone();
        Arrays.sort(values);
        long total = 0;
        for (int i = 0; i < n; i++) {
            long value = values[n - 1 - i];
            long count = counts[n - 1 - i];
            total = (total + value * count) % MOD;
        }
        return (int) total;
    }
}
