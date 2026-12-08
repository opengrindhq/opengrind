class Solution {
    private int[] parent;
    private int count;

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    private void join(int a, int b) {
        int ra = find(a), rb = find(b);
        if (ra != rb) {
            parent[ra] = rb;
            count--;
        }
    }

    private static int tri(int n, int i, int j, int side) {
        return 4 * (i * n + j) + side;
    }

    public int regionsBySlashes(String[] grid) {
        final int TOP = 0, RIGHT = 1, BOTTOM = 2, LEFT = 3;
        int n = grid.length;
        parent = new int[4 * n * n];
        for (int x = 0; x < parent.length; x++) parent[x] = x;
        count = parent.length;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                char c = grid[i].charAt(j);
                if (c == '/') {
                    join(tri(n, i, j, TOP), tri(n, i, j, LEFT));
                    join(tri(n, i, j, BOTTOM), tri(n, i, j, RIGHT));
                } else if (c == '\\') {
                    join(tri(n, i, j, TOP), tri(n, i, j, RIGHT));
                    join(tri(n, i, j, LEFT), tri(n, i, j, BOTTOM));
                } else {
                    join(tri(n, i, j, TOP), tri(n, i, j, RIGHT));
                    join(tri(n, i, j, TOP), tri(n, i, j, BOTTOM));
                    join(tri(n, i, j, TOP), tri(n, i, j, LEFT));
                }
                if (j + 1 < n) join(tri(n, i, j, RIGHT), tri(n, i, j + 1, LEFT));
                if (i + 1 < n) join(tri(n, i, j, BOTTOM), tri(n, i + 1, j, TOP));
            }
        }
        return count;
    }
}
