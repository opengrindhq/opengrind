class Solution {
    public int cutOffTree(int[][] forest) {
        if (forest[0][0] == 0) return -1;
        int m = forest.length;
        int n = forest[0].length;
        List<int[]> trees = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (forest[r][c] > 1) trees.add(new int[]{forest[r][c], r, c});
            }
        }
        trees.sort((a, b) -> Integer.compare(a[0], b[0]));

        int total = 0;
        int cr = 0;
        int cc = 0;
        for (int[] tree : trees) {
            int tr = tree[1];
            int tc = tree[2];
            int[][] steps = new int[m][n];
            for (int[] row : steps) Arrays.fill(row, -1);
            int leg = bfs(forest, steps, cr, cc, tr, tc);
            if (leg == -1) return -1;
            total += leg;
            cr = tr;
            cc = tc;
        }
        return total;
    }

    private int bfs(int[][] forest, int[][] steps, int sr, int sc, int tr, int tc) {
        steps[sr][sc] = 0;
        if (sr == tr && sc == tc) return 0;
        int m = forest.length;
        int n = forest[0].length;
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        Queue<int[]> queue = new ArrayDeque<>();
        queue.offer(new int[]{sr, sc});
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int r = cell[0];
            int c = cell[1];
            for (int[] dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && forest[nr][nc] != 0 && steps[nr][nc] == -1) {
                    steps[nr][nc] = steps[r][c] + 1;
                    if (nr == tr && nc == tc) return steps[nr][nc];
                    queue.offer(new int[]{nr, nc});
                }
            }
        }
        return -1;
    }
}
