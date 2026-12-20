class Solution {
    public int[] spiralOrder(int[][] matrix) {
        int rows = matrix.length, cols = matrix[0].length;
        int cells = rows * cols;
        boolean[][] seen = new boolean[rows][cols];
        // Right, down, left, up: each turn moves to the next direction, clockwise.
        int[][] dirs = {{0, 1}, {1, 0}, {0, -1}, {-1, 0}};
        int r = 0, c = 0, d = 0;
        int[] out = new int[cells];
        for (int k = 0; k < cells; k++) {
            out[k] = matrix[r][c];
            seen[r][c] = true;
            int nr = r + dirs[d][0], nc = c + dirs[d][1];
            // Turn when the next cell is off the grid or already taken.
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || seen[nr][nc]) {
                d = (d + 1) % 4;
                nr = r + dirs[d][0];
                nc = c + dirs[d][1];
            }
            r = nr;
            c = nc;
        }
        return out;
    }
}
