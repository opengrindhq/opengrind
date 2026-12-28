class Solution {
    private int root(int[] parent, int v) {
        while (parent[v] != v) {
            parent[v] = parent[parent[v]];
            v = parent[v];
        }
        return v;
    }

    private void join(int[] parent, int a, int b) {
        parent[root(parent, a)] = root(parent, b);
    }

    public boolean canReachCorner(int xCorner, int yCorner, int[][] circles) {
        long X = xCorner, Y = yCorner;
        int m = circles.length;
        int topLeft = m, bottomRight = m + 1;
        int[] parent = new int[m + 2];
        for (int i = 0; i < m + 2; i++) parent[i] = i;
        for (int i = 0; i < m; i++) {
            long x = circles[i][0], y = circles[i][1], r = circles[i][2];
            long cx = Math.min(x, X), cy = Math.min(y, Y);
            long r2 = r * r;
            long dTL = Math.min(x * x + (y - cy) * (y - cy), (y - Y) * (y - Y) + (x - cx) * (x - cx));
            if (dTL <= r2) join(parent, i, topLeft);
            long dBR = Math.min(y * y + (x - cx) * (x - cx), (x - X) * (x - X) + (y - cy) * (y - cy));
            if (dBR <= r2) join(parent, i, bottomRight);
        }
        for (int i = 0; i < m; i++) {
            for (int j = i + 1; j < m; j++) {
                long dx = (long) circles[i][0] - circles[j][0];
                long dy = (long) circles[i][1] - circles[j][1];
                long sr = (long) circles[i][2] + circles[j][2];
                long apart = dx * dx + dy * dy, reach = sr * sr;
                if (apart <= reach) {
                    // (mx / sr, my / sr) is a point in both circles; an overlap outside the rectangle blocks nothing
                    long mx = (long) circles[i][0] * circles[j][2] + (long) circles[j][0] * circles[i][2];
                    long my = (long) circles[i][1] * circles[j][2] + (long) circles[j][1] * circles[i][2];
                    if (mx < sr * X && my < sr * Y) join(parent, i, j);
                }
            }
        }
        return root(parent, topLeft) != root(parent, bottomRight);
    }
}
