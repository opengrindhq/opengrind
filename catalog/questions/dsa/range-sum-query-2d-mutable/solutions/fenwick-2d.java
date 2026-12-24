class NumMatrix {
    private final int m;
    private final int n;
    private final int[][] values;
    private final int[][] tree;  // block (i, j) ends at row i and column j, counted from 1

    public NumMatrix(int[][] matrix) {
        m = matrix.length;
        n = matrix[0].length;
        values = new int[m][];
        for (int i = 0; i < m; i++) values[i] = matrix[i].clone();
        // Totals from the top left corner, used once, so each block's sum is set in constant time.
        int[][] prefix = new int[m + 1][n + 1];
        for (int i = 1; i <= m; i++)
            for (int j = 1; j <= n; j++)
                prefix[i][j] = matrix[i - 1][j - 1] + prefix[i - 1][j] + prefix[i][j - 1] - prefix[i - 1][j - 1];
        tree = new int[m + 1][n + 1];
        for (int i = 1; i <= m; i++) {
            int height = i & -i;
            for (int j = 1; j <= n; j++) {
                int left = j - (j & -j);
                tree[i][j] = prefix[i][j] - prefix[i - height][j] - prefix[i][left] + prefix[i - height][left];
            }
        }
    }

    public void update(int row, int col, int val) {
        int delta = val - values[row][col];
        values[row][col] = val;
        int i = row + 1;
        while (i <= m) {
            int height = i & -i;
            int j = col + 1;
            while (j <= n) {
                tree[i][j] += delta;
                int width = j & -j;
                j += width;
            }
            i += height;
        }
    }

    // Sum of the first `rows` rows, in the first `cols` columns.
    private int prefixSum(int rows, int cols) {
        int total = 0, i = rows;
        while (i > 0) {
            int height = i & -i;
            int j = cols;
            while (j > 0) {
                total += tree[i][j];
                int width = j & -j;
                j -= width;
            }
            i -= height;
        }
        return total;
    }

    public int sumRegion(int row1, int col1, int row2, int col2) {
        int whole = prefixSum(row2 + 1, col2 + 1);
        int above = prefixSum(row1, col2 + 1);
        int left = prefixSum(row2 + 1, col1);
        int corner = prefixSum(row1, col1);
        return whole - above - left + corner;
    }
}
