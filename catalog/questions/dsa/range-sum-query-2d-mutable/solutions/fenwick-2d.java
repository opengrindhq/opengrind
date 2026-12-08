class NumMatrix {
    private final int m;
    private final int n;
    private final int[][] values;
    private final int[][] tree;  // 1-based two-dimensional Fenwick tree

    public NumMatrix(int[][] matrix) {
        m = matrix.length;
        n = matrix[0].length;
        values = new int[m][];
        for (int i = 0; i < m; i++) values[i] = matrix[i].clone();
        int[][] pre = new int[m + 1][n + 1];
        for (int i = 1; i <= m; i++)
            for (int j = 1; j <= n; j++)
                pre[i][j] = matrix[i - 1][j - 1] + pre[i - 1][j] + pre[i][j - 1] - pre[i - 1][j - 1];
        tree = new int[m + 1][n + 1];
        for (int i = 1; i <= m; i++)
            for (int j = 1; j <= n; j++) {
                int li = i - (i & -i), lj = j - (j & -j);
                tree[i][j] = pre[i][j] - pre[li][j] - pre[i][lj] + pre[li][lj];
            }
    }

    public void update(int row, int col, int val) {
        int delta = val - values[row][col];
        values[row][col] = val;
        for (int i = row + 1; i <= m; i += i & -i)
            for (int j = col + 1; j <= n; j += j & -j)
                tree[i][j] += delta;
    }

    public int sumRegion(int row1, int col1, int row2, int col2) {
        return prefix(row2 + 1, col2 + 1) - prefix(row1, col2 + 1) - prefix(row2 + 1, col1) + prefix(row1, col1);
    }

    private int prefix(int row, int col) {
        int total = 0;
        for (int i = row; i > 0; i -= i & -i)
            for (int j = col; j > 0; j -= j & -j)
                total += tree[i][j];
        return total;
    }
}
