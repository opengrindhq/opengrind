class Solution {
    // The latest line stored at the places lo up to hi - 1 of the tree's bottom row.
    private int latestBetween(int[] tree, int lo, int hi) {
        int latest = -1;
        while (lo < hi) {
            if ((lo & 1) == 1) latest = Math.max(latest, tree[lo++]);
            if ((hi & 1) == 1) latest = Math.max(latest, tree[--hi]);
            lo >>= 1;
            hi >>= 1;
        }
        return latest;
    }

    public long maxRectangleArea(int[] x_coord, int[] y_coord) {
        int n = x_coord.length;
        // Each point as one number, x first, so sorting orders by x and then by y.
        long[] points = new long[n];
        for (int k = 0; k < n; k++) points[k] = ((long) x_coord[k] << 32) | y_coord[k];
        Arrays.sort(points);
        int[] ys = Arrays.stream(y_coord).sorted().distinct().toArray();
        int size = 1;
        while (size < ys.length) size *= 2;
        // last holds, for each height, the latest line with a point there (-1 for none).
        // tree holds the same for each range of heights.
        int[] last = new int[ys.length];
        Arrays.fill(last, -1);
        int[] tree = new int[2 * size];
        Arrays.fill(tree, -1);
        long best = -1;
        int start = 0;
        while (start < n) {
            int line = (int) (points[start] >> 32);
            int end = start;
            while (end < n && (int) (points[end] >> 32) == line) end++;
            // Only neighbours on this line can form a right side.
            for (int k = start; k + 1 < end; k++) {
                int bottom = (int) points[k], top = (int) points[k + 1];
                int low = Arrays.binarySearch(ys, bottom), high = Arrays.binarySearch(ys, top);
                int left = last[low], leftTop = last[high];
                // Both left corners must be the latest points at their heights.
                if (left < 0 || leftTop != left) continue;
                // No height strictly between may have a point on the left line or after it.
                int between = latestBetween(tree, low + 1 + size, high + size);
                if (between >= left) continue;
                long area = (long) (line - left) * (top - bottom);
                best = Math.max(best, area);
            }
            // Store the line only after its own pairs are checked.
            for (int k = start; k < end; k++) {
                int at = Arrays.binarySearch(ys, (int) points[k]);
                last[at] = line;
                for (int node = at + size; node > 0; node >>= 1) tree[node] = line;
            }
            start = end;
        }
        return best;
    }
}
