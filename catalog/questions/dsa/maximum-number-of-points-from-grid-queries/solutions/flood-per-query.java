class Solution {
    public int[] maxPoints(int[][] grid, int[] queries) {
        int rows = grid.length, cols = grid[0].length;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int limit = queries[i];
            if (grid[0][0] >= limit) {
                continue;  // the answer stays 0
            }
            boolean[][] seen = new boolean[rows][cols];
            seen[0][0] = true;
            Deque<int[]> queue = new ArrayDeque<>();
            queue.add(new int[]{0, 0});
            int count = 0;
            while (!queue.isEmpty()) {
                int[] cell = queue.poll();
                int r = cell[0], c = cell[1];
                count++;
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] < limit) {
                        seen[nr][nc] = true;
                        queue.add(new int[]{nr, nc});
                    }
                }
            }
            answer[i] = count;
        }
        return answer;
    }
}
