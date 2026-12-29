class Solution {
    public long maxScore(int[] points, int m) {
        int n = points.length;
        if (m < n) return 0;  // too few moves to land on every cell

        long best = points[0];  // walking straight across once already gives the smallest of the points
        for (int p : points) best = Math.min(best, p);
        while (true) {
            long target = best + 1;
            boolean found = false;
            for (int end = n - 1; end >= 0; end--) {
                if (fits(points, m, target, end)) {
                    found = true;
                    break;
                }
            }
            if (!found) return best;
            best = target;
        }
    }

    private boolean fits(int[] points, int m, long target, int end) {
        int n = points.length;
        // the straight walk: right to the last cell, then back to the end
        long straight = 2L * n - 1 - end;
        long[] walk = new long[n], need = new long[n];
        for (int i = 0; i < n; i++) {
            walk[i] = (i < end || i == n - 1) ? 1 : 2;
            // landings each cell needs: the target divided by its points, rounded up
            need[i] = (target + points[i] - 1) / points[i];
        }
        long[] lands = walk.clone();
        long bounces = 0;
        for (int i = 0; i < n; i++) {
            if (lands[i] < need[i]) {
                long shortBy = need[i] - lands[i];
                // every cell to the left is settled, so bounce with the right neighbour if there is one
                int partner = i < n - 1 ? i + 1 : i - 1;
                lands[i] += shortBy;
                lands[partner] += shortBy;
                bounces += shortBy;
                long moves = straight + 2 * bounces;
                if (moves > m) return false;
            }
        }
        return straight + 2 * bounces <= m;
    }
}
