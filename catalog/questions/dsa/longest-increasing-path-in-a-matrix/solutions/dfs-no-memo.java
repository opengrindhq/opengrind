class Solution {
    private static final int[][] MOVES = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};

    public int longestIncreasingPath(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        int longest = 1;
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++) {
                int length = walk(matrix, r, c, matrix[r][c]);
                int before = longest;
                longest = Math.max(before, length);
            }
        return longest;
    }

    // The longest path that starts at (i, j), which holds value, found by trying every larger neighbour, with no memory.
    private int walk(int[][] matrix, int i, int j, int value) {
        int m = matrix.length, n = matrix[0].length;
        int best = 1;
        for (int[] move : MOVES) {
            int a = i + move[0], b = j + move[1];
            if (a >= 0 && a < m && b >= 0 && b < n && matrix[a][b] > value)
                best = Math.max(best, 1 + walk(matrix, a, b, matrix[a][b]));
        }
        return best;
    }
}
