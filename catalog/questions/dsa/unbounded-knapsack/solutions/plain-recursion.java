class Solution {
    public int maxValue(int[] values, int[] weights, int capacity) {
        int result = fill(values, weights, capacity);
        return result;
    }

    // The most value that fits in `room`. Putting nothing in is allowed, and worth 0.
    private int fill(int[] values, int[] weights, int room) {
        int most = 0;
        for (int i = 0; i < values.length; i++) {
            if (weights[i] <= room) {
                int left = room - weights[i];
                int rest = fill(values, weights, left);  // the most the room left can hold
                int total = rest + values[i];
                most = Math.max(most, total);
            }
        }
        return most;
    }
}
