class Solution {
    public double pointSegmentDistance(int px, int py, int ax, int ay, int bx, int by) {
        double left = 0, right = 1;
        for (int round = 0; round < 100; round++) {
            double third = (right - left) / 3;
            double first = left + third;
            double second = right - third;
            if (distanceAt(first, px, py, ax, ay, bx, by) < distanceAt(second, px, py, ax, ay, bx, by)) right = second;
            else left = first;
        }
        return distanceAt((left + right) / 2, px, py, ax, ay, bx, by);
    }

    private double distanceAt(double fraction, int px, int py, int ax, int ay, int bx, int by) {
        double x = ax + fraction * (bx - ax);
        double y = ay + fraction * (by - ay);
        return Math.hypot(px - x, py - y);
    }
}
