class Solution {
    public int maxSumRangeQuery(int[] nums, int[][] requests) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        // change[i] is how much the count differs from position i - 1 to position i. One extra box past the end.
        long[] change = new long[n + 1];
        for (int[] request : requests) {
            int start = request[0], end = request[1];
            int past = end + 1; // the first position the request doesn't cover
            change[start] += 1;
            change[past] -= 1;
        }
        long[] counts = new long[n]; // how many requests cover each position
        long running = 0;
        for (int i = 0; i < n; i++) {
            running += change[i];
            counts[i] = running;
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
