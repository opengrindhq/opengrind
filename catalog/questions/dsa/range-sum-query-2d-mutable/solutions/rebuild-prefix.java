class NumMatrix {
    private final int[][] matrix;
    private int[][] prefix;  // prefix[i][j] is the sum of every cell above row i and left of column j

    public NumMatrix(int[][] matrix) {
        this.matrix = new int[matrix.length][];
        for (int i = 0; i < matrix.length; i++) this.matrix[i] = matrix[i].clone();
        prefix = build();
    }

    private int[][] build() {
        int m = matrix.length, n = matrix[0].length;
        int[][] prefix = new int[m + 1][n + 1];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                prefix[i + 1][j + 1] = matrix[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j];
        return prefix;
    }

    public void update(int row, int col, int val) {
        matrix[row][col] = val;
        prefix = build();
    }

    public int sumRegion(int row1, int col1, int row2, int col2) {
        int answer = prefix[row2 + 1][col2 + 1];
        int above = prefix[row1][col2 + 1];
        answer -= above;
        int left = prefix[row2 + 1][col1];
        answer -= left;
        int corner = prefix[row1][col1];  // above and left both held it, so it was taken away twice
        answer += corner;
        return answer;
    }
}
