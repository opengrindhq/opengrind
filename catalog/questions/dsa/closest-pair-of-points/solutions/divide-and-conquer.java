class Solution {
    static class Res {
        long best;
        long[][] sorted;

        Res(long best, long[][] sorted) {
            this.best = best;
            this.sorted = sorted;
        }
    }

    static final Comparator<long[]> BY_Y = (a, b) -> Long.compare(a[1], b[1]);

    public long closestPair(int[][] points) {
        long[][] pts = new long[points.length][2];
        for (int i = 0; i < points.length; i++) {
            pts[i][0] = points[i][0];
            pts[i][1] = points[i][1];
        }
        Arrays.sort(pts, (a, b) -> a[0] != b[0] ? Long.compare(a[0], b[0]) : Long.compare(a[1], b[1]));
        return solve(pts, 0, pts.length).best;
    }

    static long dist(long[] a, long[] b) {
        long dx = a[0] - b[0], dy = a[1] - b[1];
        return dx * dx + dy * dy;
    }

    static Res solve(long[][] pts, int lo, int hi) {
        if (hi - lo <= 3) {
            long best = Long.MAX_VALUE;
            for (int i = lo; i < hi; i++)
                for (int j = i + 1; j < hi; j++)
                    best = Math.min(best, dist(pts[i], pts[j]));
            long[][] out = Arrays.copyOfRange(pts, lo, hi);
            Arrays.sort(out, BY_Y);
            return new Res(best, out);
        }
        int mid = (lo + hi) / 2;
        long midX = pts[mid][0];
        Res left = solve(pts, lo, mid);
        Res right = solve(pts, mid, hi);
        long best = Math.min(left.best, right.best);
        long[][] merged = new long[hi - lo][];
        int i = 0, j = 0, k = 0;
        while (i < left.sorted.length && j < right.sorted.length) {
            if (BY_Y.compare(left.sorted[i], right.sorted[j]) <= 0) merged[k++] = left.sorted[i++];
            else merged[k++] = right.sorted[j++];
        }
        while (i < left.sorted.length) merged[k++] = left.sorted[i++];
        while (j < right.sorted.length) merged[k++] = right.sorted[j++];
        List<long[]> strip = new ArrayList<>();
        for (long[] p : merged) {
            long dx = p[0] - midX;
            if (dx * dx < best) strip.add(p);
        }
        for (int a = 0; a < strip.size(); a++) {
            for (int b = a + 1; b < strip.size(); b++) {
                long dy = strip.get(b)[1] - strip.get(a)[1];
                long gap = dy * dy;
                if (gap >= best) break;
                long d = dist(strip.get(a), strip.get(b));
                best = Math.min(best, d);
            }
        }
        return new Res(best, merged);
    }
}
