class Solution {
    public int shortestPath(int[][] grid, int k) {
        int m = grid.length;
        int n = grid[0].length;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        Set<Integer> seen = new HashSet<>();  // row, column and removals used, packed into one number
        ArrayDeque<int[]> queue = new ArrayDeque<>();  // row, column, removals used, steps
        seen.add(0);
        queue.add(new int[]{0, 0, 0, 0});
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1], used = cur[2], steps = cur[3];
            if (r == m - 1 && c == n - 1) return steps;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
                int nu = used + grid[nr][nc];
                if (nu > k) continue;
                int key = (nr * n + nc) * (k + 1) + nu;
                if (!seen.add(key)) continue;
                queue.add(new int[]{nr, nc, nu, steps + 1});
            }
        }
        return -1;
    }
}
