class Solution {
    public int[] slopeExtremes(int[][] points) {
        // Rise and run of pair i, with the run always positive.
        int hi = 0, lo = 0;
        long hiDy = points[1][1] - points[0][1];
        long hiDx = points[1][0] - points[0][0];
        if (hiDx < 0) {
            hiDx = -hiDx;
            hiDy = -hiDy;
        }
        long loDy = hiDy, loDx = hiDx;
        for (int i = 1; i + 1 < points.length; i++) {
            long dx = (long) points[i + 1][0] - points[i][0];
            long dy = (long) points[i + 1][1] - points[i][1];
            if (dx < 0) {
                dx = -dx;
                dy = -dy;
            }
            if (dy * hiDx > hiDy * dx) {
                hi = i;
                hiDy = dy;
                hiDx = dx;
            }
            if (dy * loDx < loDy * dx) {
                lo = i;
                loDy = dy;
                loDx = dx;
            }
        }
        return new int[] {hi, lo};
    }
}
