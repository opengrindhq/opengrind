class Solution {
    public int cutOffTree(int[][] forest) {
        if (forest == null || forest.length == 0 || forest[0].length == 0 || forest[0][0] == 0) {
            return -1;
        }

        int m = forest.length;
        int n = forest[0].length;
        List<int[]> trees = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (forest[r][c] > 1) {
                    trees.add(new int[]{forest[r][c], r, c});
                }
            }
        }
        trees.sort((a, b) -> Integer.compare(a[0], b[0]));

        int cr = 0, cc = 0;
        int total = 0;
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};

        for (int[] t : trees) {
            int d = bfs(forest, m, n, cr, cc, t[1], t[2], dirs);
            if (d == -1) return -1;
            total += d;
            cr = t[1];
            cc = t[2];
        }
        return total;
    }

    private int bfs(int[][] forest, int m, int n, int sr, int sc, int tr, int tc, int[][] dirs) {
        if (sr == tr && sc == tc) return 0;
        Queue<int[]> q = new LinkedList<>();
        boolean[][] visited = new boolean[m][n];
        q.offer(new int[]{sr, sc, 0});
        visited[sr][sc] = true;

        while (!q.isEmpty()) {
            int[] curr = q.poll();
            int r = curr[0], c = curr[1], d = curr[2];
            for (int[] dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && !visited[nr][nc] && forest[nr][nc] != 0) {
                    if (nr == tr && nc == tc) return d + 1;
                    visited[nr][nc] = true;
                    q.offer(new int[]{nr, nc, d + 1});
                }
            }
        }
        return -1;
    }
}
