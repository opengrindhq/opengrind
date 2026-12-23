class Solution {
    public int maxValue(int[] values, int[] weights, int capacity) {
        // best[room] is the most value a bag with that much room can hold.
        int[] best = new int[capacity + 1];
        for (int room = 1; room <= capacity; room++) {
            // Anything that fits in a smaller bag still fits in this one.
            int most = best[room - 1];
            for (int i = 0; i < values.length; i++) {
                if (weights[i] <= room) {
                    int left = room - weights[i];
                    int total = best[left] + values[i];
                    most = Math.max(most, total);
                }
            }
            best[room] = most;
        }
        return best[capacity];
    }
}
