class Solution {
    public int countDistinctIslands(int[][] grid) {
        int n = grid.length, m = grid[0].length;
        boolean[][] seen = new boolean[n][m];
        Set<String> shapes = new HashSet<>();
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                if (grid[i][j] != 1 || seen[i][j]) continue;
                // (i, j) is the first cell of a new island: the one every offset is measured from.
                List<int[]> shape = new ArrayList<>();
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[]{i, j});
                seen[i][j] = true;
                while (!stack.isEmpty()) {
                    int[] cur = stack.pop();
                    int r = cur[0], c = cur[1];
                    int down = r - i, right = c - j; // right is negative for a cell to the left
                    shape.add(new int[]{down, right});
                    for (int d = 0; d < 4; d++) {
                        int nr = r + dr[d], nc = c + dc[d];
                        if (nr >= 0 && nr < n && nc >= 0 && nc < m && grid[nr][nc] == 1 && !seen[nr][nc]) {
                            seen[nr][nc] = true;
                            stack.push(new int[]{nr, nc});
                        }
                    }
                }
                shape.sort((a, b) -> a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);
                StringBuilder text = new StringBuilder();
                for (int[] p : shape) text.append(p[0]).append(',').append(p[1]).append(';');
                String key = text.toString();
                boolean isNew = !shapes.contains(key);
                if (isNew) shapes.add(key);
            }
        }
        return shapes.size();
    }
}
