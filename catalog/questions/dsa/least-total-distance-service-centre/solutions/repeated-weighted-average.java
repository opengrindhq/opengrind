class Solution {
    private double totalAt(int[][] positions, double x, double y) {
        double sum = 0;
        for (int[] p : positions) sum += Math.hypot(p[0] - x, p[1] - y);
        return sum;
    }

    public double getMinDistSum(int[][] positions) {
        int n = positions.length;
        double x = 0, y = 0;
        for (int[] p : positions) {
            x += p[0];
            y += p[1];
        }
        x /= n;
        y /= n;
        for (int round = 0; round < 5000; round++) {
            double wx = 0, wy = 0, total = 0;
            for (int[] p : positions) {
                double d = Math.hypot(p[0] - x, p[1] - y);
                if (d < 1e-12) continue;
                wx += p[0] / d;
                wy += p[1] / d;
                total += 1 / d;
            }
            if (total == 0) break;
            double nx = wx / total, ny = wy / total;
            double moved = Math.abs(nx - x) + Math.abs(ny - y);
            x = nx;
            y = ny;
            if (moved < 1e-11) break;
        }
        // The rounds can leave a customer's own spot, so try those spots too.
        double best = totalAt(positions, x, y);
        for (int[] p : positions) best = Math.min(best, totalAt(positions, p[0], p[1]));
        return best;
    }
}
