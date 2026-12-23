class Solution {
    public int[][] updateMatrix(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int[][] result = new int[m][n];
        int[][] moves = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (mat[r][c] == 0) continue;
                boolean[][] seen = new boolean[m][n];
                seen[r][c] = true;
                java.util.List<int[]> frontier = new java.util.ArrayList<>();
                frontier.add(new int[] {r, c});
                int steps = 0;
                while (!hasZero(mat, frontier)) {
                    steps++;
                    java.util.List<int[]> nxt = new java.util.ArrayList<>();
                    for (int[] cell : frontier) {
                        for (int[] move : moves) {
                            int ny = cell[0] + move[0], nx = cell[1] + move[1];
                            if (ny >= 0 && ny < m && nx >= 0 && nx < n && !seen[ny][nx]) {
                                seen[ny][nx] = true;
                                nxt.add(new int[] {ny, nx});
                            }
                        }
                    }
                    frontier = nxt;
                }
                result[r][c] = steps;
            }
        }
        return result;
    }

    private boolean hasZero(int[][] mat, java.util.List<int[]> frontier) {
        for (int[] cell : frontier) {
            if (mat[cell[0]][cell[1]] == 0) return true;
        }
        return false;
    }
}
