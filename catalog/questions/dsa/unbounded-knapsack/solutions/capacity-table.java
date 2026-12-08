class Solution {
    public int maxValue(int[] values, int[] weights, int capacity) {
        int[] best = new int[capacity + 1];
        for (int room = 1; room <= capacity; room++) {
            best[room] = best[room - 1];
            for (int i = 0; i < values.length; i++) {
                if (weights[i] <= room)
                    best[room] = Math.max(best[room], best[room - weights[i]] + values[i]);
            }
        }
        return best[capacity];
    }
}
