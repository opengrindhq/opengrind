class Solution {
    public int maximalSquare(char[][] matrix) {
        int rows = matrix.length;
        int cols = matrix[0].length;
        int[] previous = new int[cols + 1];
        int[] current = new int[cols + 1];
        int best = 0;
        for (int r = 0; r < rows; r++) {
            Arrays.fill(current, 0);
            for (int c = 0; c < cols; c++) {
                if (matrix[r][c] == '1') {
                    current[c + 1] = Math.min(previous[c], Math.min(previous[c + 1], current[c])) + 1;
                    best = Math.max(best, current[c + 1]);
                }
            }
            int[] swap = previous;
            previous = current;
            current = swap;
        }
        return best * best;
    }
}
