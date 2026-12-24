class Solution {
    public int numSubmatrixSumTarget(int[][] matrix, int target) {
        int rows = matrix.length, cols = matrix[0].length;
        // sums[r][c] is the total of every cell above row r and left of column c.
        int[][] sums = new int[rows + 1][cols + 1];
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                sums[r + 1][c + 1] = matrix[r][c] + sums[r][c + 1] + sums[r + 1][c] - sums[r][c];
            }
        }
        int count = 0;
        for (int top = 0; top < rows; top++) {
            for (int bottom = top; bottom < rows; bottom++) {
                for (int left = 0; left < cols; left++) {
                    for (int right = left; right < cols; right++) {
                        int whole = sums[bottom + 1][right + 1];
                        int above = sums[top][right + 1];
                        int beside = sums[bottom + 1][left];
                        int corner = sums[top][left];  // in both above and beside, so it goes back once
                        int total = whole - above - beside + corner;
                        if (total == target) count++;
                    }
                }
            }
        }
        return count;
    }
}
