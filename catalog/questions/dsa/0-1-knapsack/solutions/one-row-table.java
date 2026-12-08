class Solution {
    public int knapsackMaxValue(int[] values, int[] weights, int capacity) {
        // best[room] is the most value that fits in `room` weight, using the items seen so far.
        int[] best = new int[capacity + 1];
        for (int i = 0; i < values.length; i++) {
            // Going down keeps each item to a single use.
            for (int room = capacity; room >= weights[i]; room--) {
                best[room] = Math.max(best[room], best[room - weights[i]] + values[i]);
            }
        }
        return best[capacity];
    }
}
