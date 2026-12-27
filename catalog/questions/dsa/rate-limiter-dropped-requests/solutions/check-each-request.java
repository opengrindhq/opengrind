class Solution {
    public int countDropped(int[] timestamps) {
        int[] widths = {1, 10, 60};
        int[] limits = {3, 20, 60};
        int dropped = 0;
        for (int i = 0; i < timestamps.length; i++) {
            int t = timestamps[i];
            int[] counts = {0, 0, 0};
            boolean over = false;
            for (int k = 0; k < 3; k++) {
                for (int j = 0; j <= i; j++) {
                    if (timestamps[j] > t - widths[k]) {
                        counts[k]++;
                    }
                }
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
