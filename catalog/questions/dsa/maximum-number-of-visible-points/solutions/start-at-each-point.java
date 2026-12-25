class Solution {
    public int visiblePoints(int[][] points, int angle, int[] location) {
        double eps = 1e-9;
        int atSpot = 0;
        List<Double> dirs = new ArrayList<>();
        for (int[] p : points) {
            int dx = p[0] - location[0], dy = p[1] - location[1];
            if (dx == 0 && dy == 0) {
                atSpot++;  // always seen, whichever way the watcher faces
                continue;
            }
            double d = Math.toDegrees(Math.atan2(dy, dx));
            if (d < 0) d += 360.0;
            dirs.add(d);
        }
        int n = dirs.size();
        double[] gaps = new double[n];
        int best = 0;
        // Some best wedge starts at one of the directions, so try each direction as its start.
        for (double start : dirs) {
            // How far counterclockwise each direction is from the start.
            for (int k = 0; k < n; k++) {
                gaps[k] = (dirs.get(k) - start + 360.0) % 360.0;
            }
            int seen = 0;
            for (double gap : gaps) {
                if (gap <= angle + eps || gap >= 360.0 - eps) seen++;
            }
            best = Math.max(best, seen);
        }
        return best + atSpot;
    }
}
