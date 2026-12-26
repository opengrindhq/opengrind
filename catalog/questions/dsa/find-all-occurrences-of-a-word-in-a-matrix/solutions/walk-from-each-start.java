class Solution {
    public int countOccurrences(char[][] matrix, String word) {
        int rows = matrix.length, cols = matrix[0].length;
        boolean[][] seen = new boolean[rows][cols];
        int count = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (matrix[r][c] == word.charAt(0)) {
                    int ways = walk(matrix, seen, word, r, c, 1);
                    count += ways;
                }
        return count;
    }

    private int walk(char[][] matrix, boolean[][] seen, String word, int r, int c, int k) {
        if (k == word.length()) return 1;
        int rows = matrix.length, cols = matrix[0].length;
        char wanted = word.charAt(k);
        int total = 0;
        seen[r][c] = true;
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++) {
                if (dr == 0 && dc == 0) continue;
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                if (seen[nr][nc] || matrix[nr][nc] != wanted) continue;
                total += walk(matrix, seen, word, nr, nc, k + 1);
            }
        seen[r][c] = false;
        return total;
    }
}
