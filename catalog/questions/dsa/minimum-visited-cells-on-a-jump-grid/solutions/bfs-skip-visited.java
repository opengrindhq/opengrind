class Solution {
    public int minimumVisitedCells(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        // Each row and column keeps pointers that skip past cells already reached, so every cell is found once.
        int[][] rowNext = new int[m][n + 1];
        int[][] colNext = new int[n][m + 1];
        for (int i = 0; i < m; i++) for (int j = 0; j <= n; j++) rowNext[i][j] = j;
        for (int j = 0; j < n; j++) for (int i = 0; i <= m; i++) colNext[j][i] = i;

        java.util.ArrayDeque<int[]> queue = new java.util.ArrayDeque<>();
        reach(rowNext, colNext, 0, 0);
        queue.add(new int[]{0, 0, 1});
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int i = cur[0], j = cur[1], cells = cur[2];
            if (i == m - 1 && j == n - 1) return cells;
            int jump = grid[i][j];
            int farRight = Math.min(n - 1, j + jump);
            int firstRight = find(rowNext[i], j + 1);
            for (int k = firstRight; k <= farRight; k = find(rowNext[i], k + 1)) {
                reach(rowNext, colNext, i, k);
                queue.add(new int[]{i, k, cells + 1});
            }
            int farDown = Math.min(m - 1, i + jump);
            int firstDown = find(colNext[j], i + 1);
            for (int r = firstDown; r <= farDown; r = find(colNext[j], r + 1)) {
                reach(rowNext, colNext, r, j);
                queue.add(new int[]{r, j, cells + 1});
            }
        }
        return -1;
    }

    private static void reach(int[][] rowNext, int[][] colNext, int i, int j) {
        rowNext[i][j] = j + 1;
        colNext[j][i] = i + 1;
    }

    private static int find(int[] nxt, int x) {
        int root = x;
        while (nxt[root] != root) root = nxt[root];
        while (nxt[x] != root) {
            int following = nxt[x];
            nxt[x] = root;
            x = following;
        }
        return root;
    }
}
