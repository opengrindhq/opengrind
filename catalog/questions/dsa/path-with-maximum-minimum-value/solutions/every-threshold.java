class Solution {
    public int maximumMinimumPath(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        TreeSet<Integer> values = new TreeSet<>(Collections.reverseOrder());
        for (int[] row : grid)
            for (int v : row) values.add(v);

        int[] dx = {1, -1, 0, 0};
        int[] dy = {0, 0, 1, -1};
        for (int score : values) {
            if (grid[0][0] < score) continue;
            boolean[][] reached = new boolean[m][n];
            ArrayDeque<int[]> todo = new ArrayDeque<>();
            reached[0][0] = true;
            todo.push(new int[] {0, 0});
            while (!todo.isEmpty()) {
                int[] cell = todo.pop();
                int i = cell[0], j = cell[1];
                if (i == m - 1 && j == n - 1) return score;
                for (int d = 0; d < 4; d++) {
                    int x = i + dx[d], y = j + dy[d];
                    if (x >= 0 && x < m && y >= 0 && y < n && !reached[x][y] && grid[x][y] >= score) {
                        reached[x][y] = true;
                        todo.push(new int[] {x, y});
                    }
                }
            }
        }
        return -1;
    }
}
