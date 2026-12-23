class Solution {
    public int maximalSquare(char[][] matrix) {
        int rows = matrix.length;
        int cols = matrix[0].length;
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int size = 0;
                while (r + size < rows && c + size < cols) {
                    int side = size + 1;
                    if (allOnes(matrix, r, c, side)) {
                        size = side;
                    } else {
                        break;
                    }
                }
                best = Math.max(best, size);
            }
        }
        return best * best;
    }

    private boolean allOnes(char[][] matrix, int r, int c, int side) {
        for (int i = r; i < r + side; i++) {
            for (int j = c; j < c + side; j++) {
                if (matrix[i][j] != '1') return false;
            }
        }
        return true;
    }
}
