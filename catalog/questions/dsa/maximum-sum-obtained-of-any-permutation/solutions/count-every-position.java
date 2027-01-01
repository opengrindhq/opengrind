class Solution {
    public int maxSumRangeQuery(int[] nums, int[][] requests) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        long[] counts = new long[n]; // how many requests cover each position
        for (int[] request : requests) {
            int start = request[0], end = request[1];
            for (int position = start; position <= end; position++) {
                counts[position] += 1;
            }
        }
        // Both lists are sorted smallest first, so read them from the back.
        long[] busiest = counts.clone();
        Arrays.sort(busiest);
        int[] values = nums.clone();
        Arrays.sort(values);
        long total = 0;
        for (int i = n - 1; i >= 0; i--) {
            long value = values[i];
            long count = busiest[i];
            long product = value * count;
            total = (total + product) % MOD;
        }
        return (int) total;
    }
}
