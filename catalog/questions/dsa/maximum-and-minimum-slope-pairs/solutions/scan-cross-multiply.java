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
            // Stretch both slopes to one shared run: the rise of pair i there, then the rise of the largest so far.
            long hiNew = dy * hiDx, hiOld = hiDy * dx;
            if (hiNew > hiOld) {
                hi = i;
                hiDy = dy;
                hiDx = dx;
            }
            // The same against the smallest so far. A strict test keeps the first pair on a tie.
            long loNew = dy * loDx, loOld = loDy * dx;
            if (loNew < loOld) {
                lo = i;
                loDy = dy;
                loDx = dx;
            }
        }
        return new int[] {hi, lo};
    }
}
