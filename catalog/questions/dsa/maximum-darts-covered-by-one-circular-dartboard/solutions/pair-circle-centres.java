class Solution {
    public int numPoints(int[][] darts, int r) {
        int n = darts.length;
        int best = 1;
        long r2 = (long) r * r;
        long widest = 4 * r2; // the width of the board, squared
        for (int i = 0; i < n - 1; i++) {
            long xi = darts[i][0], yi = darts[i][1];
            for (int j = i + 1; j < n; j++) {
                long xj = darts[j][0], yj = darts[j][1];
                long dx = xj - xi, dy = yj - yi;
                long d2 = dx * dx + dy * dy;
                if (d2 > widest) continue;
                // Both centres lie on the line through the midpoint, square to the pair, at distance h from it.
                double h = Math.sqrt(r2 - d2 / 4.0);
                double d = Math.sqrt((double) d2);
                double mx = (xi + xj) / 2.0, my = (yi + yj) / 2.0;
                double ox = -dy / d * h, oy = dx / d * h;
                int first = covered(darts, r2, mx + ox, my + oy);
                int second = covered(darts, r2, mx - ox, my - oy);
                best = Math.max(best, Math.max(first, second));
            }
        }
        return best;
    }

    private int covered(int[][] darts, long r2, double cx, double cy) {
        int count = 0;
        for (int[] dart : darts) {
            double x = dart[0], y = dart[1];
            // The small allowance keeps a dart on the edge from being lost to rounding.
            if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r2 + 1e-6) count++;
        }
        return count;
    }
}
