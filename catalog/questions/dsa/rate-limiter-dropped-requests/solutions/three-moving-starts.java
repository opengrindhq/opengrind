class Solution {
    public int countDropped(int[] timestamps) {
        int[] widths = {1, 10, 60};
        int[] limits = {3, 20, 60};
        int[] lows = {0, 0, 0};  // where each window starts in the list
        int[] counts = {0, 0, 0};
        int dropped = 0;
        for (int i = 0; i < timestamps.length; i++) {
            int t = timestamps[i];
            boolean over = false;
            for (int k = 0; k < 3; k++) {
                // A time too old for this request is too old for every later one.
                while (timestamps[lows[k]] <= t - widths[k]) {
                    lows[k]++;
                }
                counts[k] = i - lows[k] + 1;
                if (counts[k] > limits[k]) {
                    over = true;
                }
            }
            if (over) {
                dropped++;
            }
        }
        return dropped;
    }
}
