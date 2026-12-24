class Solution {
    public int maximalSquare(char[][] matrix) {
        int rows = matrix.length;
        int cols = matrix[0].length;
        int[] previous = new int[cols + 1];
        int best = 0;
        for (int r = 0; r < rows; r++) {
            int[] current = new int[cols + 1];
            for (int c = 0; c < cols; c++) {
                int side = 0;
                if (matrix[r][c] == '1') {
                    int above = previous[c + 1];
                    int left = current[c];
                    int diagonal = previous[c];
                    int smallest = Math.min(above, Math.min(left, diagonal));
                    side = smallest + 1;
                }
                current[c + 1] = side;
                best = Math.max(best, side);
            }
            previous = current;
        }
        return best * best;
    }
}
