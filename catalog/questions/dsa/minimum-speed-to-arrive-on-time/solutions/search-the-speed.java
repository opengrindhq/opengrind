class Solution {
    public int minSpeedOnTime(int[] dist, double hour) {
        // The hour has at most two decimals, so this is exact.
        long hundredths = Math.round(hour * 100);
        int low = 1, high = 10_000_000;
        if (!onTime(dist, hundredths, high)) return -1;
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (onTime(dist, hundredths, mid)) {
                high = mid;  // every faster speed is on time too; mid may still be the smallest
            } else {
                low = mid + 1;  // mid is late, so every slower speed is too
            }
        }
        return low;
    }

    // Every ride but the last is rounded up: the next one leaves at a whole hour.
    private boolean onTime(int[] dist, long hundredths, int speed) {
        long wholeHours = 0;
        for (int i = 0; i + 1 < dist.length; i++) {
            wholeHours += (dist[i] + speed - 1) / speed;
        }
        // wholeHours + last ride / speed <= hour, multiplied through so that nothing is rounded.
        return 100L * (wholeHours * speed + dist[dist.length - 1]) <= hundredths * speed;
    }
}
