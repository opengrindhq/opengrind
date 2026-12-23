class Solution {
    public int[][] updateMatrix(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int[][] dist = new int[m][n];
        java.util.ArrayDeque<int[]> queue = new java.util.ArrayDeque<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                dist[r][c] = -1;
                if (mat[r][c] == 0) {
                    dist[r][c] = 0;
                    queue.add(new int[] {r, c});
                }
            }
        }
        int[][] moves = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int r = cell[0], c = cell[1];
            int steps = dist[r][c] + 1;
            for (int[] move : moves) {
                int nr = r + move[0], nc = c + move[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && dist[nr][nc] == -1) {
                    dist[nr][nc] = steps;
                    queue.add(new int[] {nr, nc});
                }
            }
        }
        return dist;
    }
}
