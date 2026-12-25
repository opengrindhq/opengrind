class Solution {
    public int minSpeedOnTime(int[] dist, double hour) {
        // The hour has at most two decimals, so this is exact.
        long hundredths = Math.round(hour * 100);
        long last = dist[dist.length - 1];
        // Every ride but the last uses at least one whole hour. This is the most the last ride can have.
        long left = hundredths - 100L * (dist.length - 1);
        if (left <= 0) return -1;
        // At this speed the rides before the last take one hour each, and the last fits in what is left.
        long longest = 0;
        for (int d : dist) longest = Math.max(longest, d);
        long low = 1, high = Math.max(longest, (100 * last + left - 1) / left);
        while (low < high) {
            long mid = low + (high - low) / 2;
            // Every ride but the last is rounded up: the next one leaves at a whole hour.
            long wholeHours = 0;
            for (int i = 0; i + 1 < dist.length; i++) {
                wholeHours += (dist[i] + mid - 1) / mid;
            }
            // wholeHours + last / mid <= hour, multiplied through so that nothing is rounded.
            if (100 * (wholeHours * mid + last) <= hundredths * mid) {
                high = mid;  // every faster speed is on time too; mid may still be the smallest
            } else {
                low = mid + 1;  // mid is late, so every slower speed is too
            }
        }
        return (int) low;
    }
}
