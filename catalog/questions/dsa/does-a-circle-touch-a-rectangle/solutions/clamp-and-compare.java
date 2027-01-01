class Solution {
    // The number from low to high that is closest to value.
    private long clamp(long value, long low, long high) {
        return Math.min(Math.max(value, low), high);
    }

    public boolean checkOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2) {
        long limit = (long) radius * radius;
        // The rectangle's nearest point to the centre, one direction at a time.
        long nearestX = clamp(xCenter, x1, x2);
        long nearestY = clamp(yCenter, y1, y2);
        long dx = nearestX - xCenter;
        long dy = nearestY - yCenter;
        long squared = dx * dx + dy * dy;
        return squared <= limit;
    }
}
