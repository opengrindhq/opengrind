class Solution {
    public int longestWithinLimit(int[] values, int limit) {
        int n = values.length;
        // From the longest down: the first length that fits is the largest that does.
        for (int length = n; length > 0; length--) {
            // What each position costs when this many are chosen.
            long[] costs = new long[n];
            for (int i = 0; i < n; i++) {
                costs[i] = (long) length * (i + 1) + values[i];
            }
            long[] cheapest = costs.clone();
            Arrays.sort(cheapest);
            cheapest = Arrays.copyOf(cheapest, length);
            long total = 0;
            for (long cost : cheapest) {
                total += cost;
            }
            if (total <= limit) {
                return length;
            }
        }
        return 0;
    }
}
