class Solution {
    public double angleClock(int hour, int minutes) {
        // One tick on the rim is one minute. The hour hand crosses 5 ticks an hour, one every 12 minutes.
        double hourTicks = (hour % 12) * 5.0 + minutes / 12.0;
        double gapTicks = Math.abs(hourTicks - minutes);
        double gap = gapTicks * 6.0;
        return Math.min(gap, 360.0 - gap);
    }
}
