class Solution {
    public boolean checkOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2) {
        // The rectangle point nearest the centre: each coordinate is held inside the rectangle's range.
        long nearestX = Math.min(Math.max(xCenter, x1), x2);
        long nearestY = Math.min(Math.max(yCenter, y1), y2);
        long dx = nearestX - xCenter;
        long dy = nearestY - yCenter;
        return dx * dx + dy * dy <= (long) radius * radius;
    }
}
