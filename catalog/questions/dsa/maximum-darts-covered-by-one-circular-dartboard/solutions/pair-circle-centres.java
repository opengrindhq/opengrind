class Solution {
    public int numPoints(int[][] darts, int r) {
        int n = darts.length;
        int best = 1;
        long r2 = (long) r * r;
        for (int i = 0; i < n; i++) {
            long xi = darts[i][0], yi = darts[i][1];
            for (int j = i + 1; j < n; j++) {
                long xj = darts[j][0], yj = darts[j][1];
                long dx = xj - xi, dy = yj - yi;
                long d2 = dx * dx + dy * dy;
                if (d2 > 4 * r2) continue;
                double h = Math.sqrt(r2 - d2 / 4.0);
                double d = Math.sqrt((double) d2);
                double mx = (xi + xj) / 2.0, my = (yi + yj) / 2.0;
                double ox = -dy / d * h, oy = dx / d * h;
                double[][] centres = {{mx + ox, my + oy}, {mx - ox, my - oy}};
                for (double[] c : centres) {
                    int count = 0;
                    for (int[] p : darts) {
                        double ex = p[0] - c[0], ey = p[1] - c[1];
                        if (ex * ex + ey * ey <= r2 + 1e-6) count++;
                    }
                    best = Math.max(best, count);
                }
            }
        }
        return best;
    }
}
