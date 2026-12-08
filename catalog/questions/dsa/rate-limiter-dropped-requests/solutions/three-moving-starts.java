class Solution {
    public int countDropped(int[] timestamps) {
        int[] widths = {1, 10, 60};
        int[] limits = {3, 20, 60};
        int[] lows = {0, 0, 0};
        int dropped = 0;
        for (int i = 0; i < timestamps.length; i++) {
            int t = timestamps[i];
            boolean over = false;
            for (int k = 0; k < 3; k++) {
                while (timestamps[lows[k]] <= t - widths[k]) {
                    lows[k]++;
                }
                if (i - lows[k] + 1 > limits[k]) {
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
