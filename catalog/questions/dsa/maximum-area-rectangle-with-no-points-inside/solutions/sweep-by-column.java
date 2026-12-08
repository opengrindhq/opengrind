class Solution {
    public long maxRectangleArea(int[] x_coord, int[] y_coord) {
        int n = x_coord.length;
        int[] ys = y_coord.clone();
        Arrays.sort(ys);
        int m = 0;
        for (int v : ys) {
            if (m == 0 || ys[m - 1] != v) ys[m++] = v;
        }
        int size = 1;
        while (size < m) size *= 2;
        // tree holds, for each range of heights, the latest x line where a point sat there (-1 for none).
        long[] tree = new long[2 * size];
        Arrays.fill(tree, -1);
        long[] last = new long[m];
        Arrays.fill(last, -1);
        Integer[] order = new Integer[n];
        for (int k = 0; k < n; k++) order[k] = k;
        final int[] xs = x_coord, heights = y_coord;
        Arrays.sort(order, (a, b) -> xs[a] != xs[b] ? Integer.compare(xs[a], xs[b]) : Integer.compare(heights[a], heights[b]));
        long best = -1;
        int i = 0;
        while (i < n) {
            int X = x_coord[order[i]];
            int j = i;
            while (j < n && x_coord[order[j]] == X) j++;
            for (int t = i; t + 1 < j; t++) {
                int a = order[t], b = order[t + 1];
                int ia = Arrays.binarySearch(ys, 0, m, y_coord[a]);
                int ib = Arrays.binarySearch(ys, 0, m, y_coord[b]);
                long left = last[ia];
                if (left < 0 || last[ib] != left) continue;
                long top = -1;
                int lo = ia + 1 + size, hi = ib + size;
                while (lo < hi) {
                    if ((lo & 1) == 1) top = Math.max(top, tree[lo++]);
                    if ((hi & 1) == 1) top = Math.max(top, tree[--hi]);
                    lo >>= 1;
                    hi >>= 1;
                }
                if (top >= left) continue;
                long area = (long) (X - left) * (y_coord[b] - y_coord[a]);
                best = Math.max(best, area);
            }
            for (int t = i; t < j; t++) {
                int idx = Arrays.binarySearch(ys, 0, m, y_coord[order[t]]);
                last[idx] = X;
                for (int node = idx + size; node > 0; node >>= 1) tree[node] = X;
            }
            i = j;
        }
        return best;
    }
}
