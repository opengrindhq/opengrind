class Solution {
    public List<List<Integer>> findFarmland(int[][] land) {
        int m = land.length, n = land[0].length;
        boolean[][] seen = new boolean[m][n];
        List<List<Integer>> groups = new ArrayList<>();
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (land[r][c] != 1 || seen[r][c]) continue;
                seen[r][c] = true;
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[]{r, c});
                int r1 = r, c1 = c, r2 = r, c2 = c;
                while (!stack.isEmpty()) {
                    int[] cell = stack.pop();
                    int y = cell[0], x = cell[1];
                    r1 = Math.min(r1, y); c1 = Math.min(c1, x);
                    r2 = Math.max(r2, y); c2 = Math.max(c2, x);
                    for (int[] step : steps) {
                        int ny = y + step[0], nx = x + step[1];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && land[ny][nx] == 1 && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            stack.push(new int[]{ny, nx});
                        }
                    }
                }
                groups.add(Arrays.asList(r1, c1, r2, c2));
            }
        }
        return groups;
    }
}
