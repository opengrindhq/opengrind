class Solution {
    private int size;
    private long[] full, cov;
    private int[] cnt;

    private void refresh(int v) {
        if (cnt[v] > 0) {
            cov[v] = full[v];
        } else if (v >= size) {
            cov[v] = 0;
        } else {
            cov[v] = cov[2 * v] + cov[2 * v + 1];
        }
    }

    // Add delta to the gaps lo .. hi-1, then refresh every node whose covered width may have changed.
    private void change(int lo, int hi, int delta) {
        int left = lo + size, right = hi + size;
        int first = left, last = right;
        while (left < right) {
            if ((left & 1) == 1) {
                cnt[left] += delta;
                refresh(left);
                left++;
            }
            if ((right & 1) == 1) {
                right--;
                cnt[right] += delta;
                refresh(right);
            }
            left >>= 1;
            right >>= 1;
        }
        for (int v = first >> 1; v >= 1; v >>= 1) refresh(v);
        for (int v = (last - 1) >> 1; v >= 1; v >>= 1) refresh(v);
    }

    public double separateSquares(int[][] squares) {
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

        // Each slab is {bottom, top, covered width}; the width holds for the whole slab.
        List<long[]> slabs = new ArrayList<>();
        int i = 0;
        while (i < events.length) {
            long y = events[i][0];
            while (i < events.length && events[i][0] == y) {
                change((int) events[i][2], (int) events[i][3], (int) events[i][1]);
                i++;
            }
            if (i < events.length) {
                slabs.add(new long[]{y, events[i][0], cov[1]});
            }
        }
        long total = 0;
        for (long[] s : slabs) total += s[2] * (s[1] - s[0]);
        long below = 0;
        for (long[] s : slabs) {
            long area = s[2] * (s[1] - s[0]);
            if (2 * (below + area) >= total) {
                return (double) s[0] + (double) (total - 2 * below) / (2.0 * (double) s[2]);
            }
            below += area;
        }
        return (double) slabs.get(slabs.size() - 1)[1];
    }
}
