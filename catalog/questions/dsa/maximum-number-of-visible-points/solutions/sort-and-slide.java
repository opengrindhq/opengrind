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
        Collections.sort(dirs);
        int n = dirs.size();
        // Each direction again a full turn later, so a wedge can pass east.
        double[] doubled = new double[2 * n];
        for (int i = 0; i < n; i++) {
            doubled[i] = dirs.get(i);
            doubled[i + n] = dirs.get(i) + 360.0;
        }
        int best = 0, j = 0;
        for (int i = 0; i < n; i++) {
            double start = doubled[i];
            double edge = start + angle;
            while (j < i + n && doubled[j] <= edge + eps) j++;
            int seen = j - i;
            best = Math.max(best, seen);
        }
        return best + atSpot;
    }
}
