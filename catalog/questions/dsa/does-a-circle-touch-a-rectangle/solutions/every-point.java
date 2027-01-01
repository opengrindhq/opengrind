class Solution {
    public boolean checkOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2) {
        long limit = (long) radius * radius;
        long smallest = Long.MAX_VALUE;
        // The corners and the centre are whole numbers, so the rectangle's nearest point is one too.
        for (long x = x1; x <= x2; x++) {
            for (long y = y1; y <= y2; y++) {
                long dx = x - xCenter;
                long dy = y - yCenter;
                long squared = dx * dx + dy * dy;
                smallest = Math.min(smallest, squared);
            }
        }
        return smallest <= limit;
    }
}
