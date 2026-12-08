class Solution {
    public boolean hasValidPath(int[][] grid) {
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int[] bit = {1, 2, 4, 8};
        int[] opp = {1, 0, 3, 2};
        int[] open = {0, 12, 3, 6, 10, 5, 9};
        int m = grid.length, n = grid[0].length;
        boolean[][] seen = new boolean[m][n];
        Deque<int[]> stack = new ArrayDeque<>();
        seen[0][0] = true;
        stack.push(new int[]{0, 0});
        while (!stack.isEmpty()) {
            int[] cell = stack.pop();
            int r = cell[0], c = cell[1];
            if (r == m - 1 && c == n - 1) return true;
            for (int d = 0; d < 4; d++) {
                if ((open[grid[r][c]] & bit[d]) == 0) continue;
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nc < 0 || nr >= m || nc >= n || seen[nr][nc]) continue;
                if ((open[grid[nr][nc]] & bit[opp[d]]) == 0) continue;
                seen[nr][nc] = true;
                stack.push(new int[]{nr, nc});
            }
        }
        return false;
    }
}
