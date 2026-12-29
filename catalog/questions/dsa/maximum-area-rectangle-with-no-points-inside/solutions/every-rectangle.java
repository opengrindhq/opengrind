class Solution {
    public long maxRectangleArea(int[] x_coord, int[] y_coord) {
        int n = x_coord.length;
        Set<Long> present = new HashSet<>();
        for (int k = 0; k < n; k++) present.add(key(x_coord[k], y_coord[k]));
        long best = -1;
        // Take each point as the bottom left corner, with each point as the top right one.
        for (int a = 0; a < n; a++) {
            for (int b = 0; b < n; b++) {
                int left = x_coord[a], bottom = y_coord[a], right = x_coord[b], top = y_coord[b];
                if (left >= right || bottom >= top) continue;
                if (!present.contains(key(left, top)) || !present.contains(key(right, bottom))) continue;
                long area = (long) (right - left) * (top - bottom);
                // Points inside or on the edges, besides the four corners.
                int others = -4;
                for (int k = 0; k < n; k++) {
                    int x = x_coord[k], y = y_coord[k];
                    if (left <= x && x <= right && bottom <= y && y <= top) others++;
                }
                if (others == 0) best = Math.max(best, area);
            }
        }
        return best;
    }

    // One number for each point: y is below 100,000,000.
    private long key(int x, int y) {
        return x * 100_000_000L + y;
    }
}
