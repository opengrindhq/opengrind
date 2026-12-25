class Solution {
    public int minSpeedOnTime(int[] dist, double hour) {
        // The hour has at most two decimals, so this is exact.
        long hundredths = Math.round(hour * 100);
        int last = dist[dist.length - 1];
        for (int speed = 1; speed <= 10_000_000; speed++) {
            // Every ride but the last is rounded up: the next one leaves at a whole hour.
            long wholeHours = 0;
            for (int i = 0; i + 1 < dist.length; i++) {
                wholeHours += (dist[i] + speed - 1) / speed;
            }
            // wholeHours + last / speed <= hour, multiplied through so that nothing is rounded.
            if (100L * (wholeHours * speed + last) <= hundredths * speed) return speed;
        }
        return -1;
    }
}
