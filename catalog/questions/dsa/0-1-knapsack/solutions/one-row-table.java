class Solution {
    public int knapsackMaxValue(int[] values, int[] weights, int capacity) {
        // best[room] is the most value that fits in `room` weight, using the items seen so far.
        int[] best = new int[capacity + 1];
        for (int i = 0; i < values.length; i++) {
            int value = values[i];
            int weight = weights[i];
            // Going down keeps each item to a single use.
            for (int room = capacity; room >= weight; room--) {
                int left = room - weight;
                int leave = best[room];
                int take = value + best[left];
                best[room] = Math.max(leave, take);
            }
        }
        return best[capacity];
    }
}
