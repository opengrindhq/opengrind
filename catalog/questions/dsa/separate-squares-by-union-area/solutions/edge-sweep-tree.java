class Solution {
    private int size;
    // full[v] is the width of node v's span; cov[v] is how much of that span the union covers.
    private long[] full, cov;
    // cnt[v] counts the squares put on node v itself; each covers its whole span.
    private int[] cnt;

    private void redo(int v) {
        if (cnt[v] > 0) {
            cov[v] = full[v];
        } else if (v >= size) {
            cov[v] = 0;
        } else {
            cov[v] = cov[2 * v] + cov[2 * v + 1];
        }
    }

    // Add delta to the gaps lo .. hi-1, then redo every node whose covered width may have changed.
    private void change(int lo, int hi, int delta) {
        int left = lo + size, right = hi + size;
        while (left < right) {
            if ((left & 1) == 1) {
                cnt[left] += delta;
                redo(left);
                left++;
            }
            if ((right & 1) == 1) {
                right--;
                cnt[right] += delta;
                redo(right);
            }
            left >>= 1;
            right >>= 1;
        }
        for (int v = (lo + size) >> 1; v >= 1; v >>= 1) redo(v);
        for (int v = (hi + size - 1) >> 1; v >= 1; v >>= 1) redo(v);
    }

    public double separateSquares(int[][] squares) {
        // Compress the x coordinates; the leaves of the tree are the gaps between neighbouring ones.
        int n = squares.length;
        long[] xs = new long[2 * n];
        for (int i = 0; i < n; i++) {
            xs[2 * i] = squares[i][0];
            xs[2 * i + 1] = (long) squares[i][0] + squares[i][2];
        }
        Arrays.sort(xs);
        int m = 0;
        for (int i = 0; i < xs.length; i++) {
            if (i == 0 || xs[i] != xs[i - 1]) {
                xs[m++] = xs[i];
            }
        }
        int leaves = m - 1;
        size = 1;
        while (size < leaves) size <<= 1;
        full = new long[2 * size];
        cov = new long[2 * size];
        cnt = new int[2 * size];
        for (int i = 0; i < leaves; i++) full[size + i] = xs[i + 1] - xs[i];
        for (int v = size - 1; v >= 1; v--) full[v] = full[2 * v] + full[2 * v + 1];

        // Each event is {height, +1 for a bottom edge or -1 for a top edge, first gap, gap after the last}.
        long[][] events = new long[2 * n][];
        for (int i = 0; i < n; i++) {
            int lo = Arrays.binarySearch(xs, 0, m, (long) squares[i][0]);
            int hi = Arrays.binarySearch(xs, 0, m, (long) squares[i][0] + squares[i][2]);
            events[2 * i] = new long[]{squares[i][1], 1, lo, hi};
            events[2 * i + 1] = new long[]{(long) squares[i][1] + squares[i][2], -1, lo, hi};
        }
        Arrays.sort(events, (a, b) -> {
            for (int k = 0; k < 4; k++) {
                if (a[k] != b[k]) return Long.compare(a[k], b[k]);
            }
            return 0;
        });

        // Sweep a line up through the edges. Between two edge heights the covered width stays the same.
        List<long[]> bands = new ArrayList<>(); // {bottom, top, covered width}
        long total = 0;
        int i = 0;
        while (i < events.length) {
            long bottom = events[i][0];
            while (i < events.length && events[i][0] == bottom) {
                int delta = (int) events[i][1], lo = (int) events[i][2], hi = (int) events[i][3];
                change(lo, hi, delta);
                i++;
            }
            if (i < events.length) {
                long top = events[i][0];
                long width = cov[1];
                total += width * (top - bottom);
                bands.add(new long[]{bottom, top, width});
            }
        }

        // Climb the bands until half of the covered area is below, then solve inside that band.
        double half = total / 2.0;
        long below = 0;
        for (long[] band : bands) {
            long low = band[0], high = band[1], covered = band[2];
            long gain = covered * (high - low);
            if (below + gain >= half) {
                return low + (half - below) / covered;
            }
            below += gain;
        }
        return (double) bands.get(bands.size() - 1)[1];
    }
}
