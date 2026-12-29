class Solution {
    public int minimizeInconvenience(int[][] grid) {
        int n = grid.length;
        int[][] dist = new int[n][n];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                dist[r][c] = grid[r][c] == 1 ? 0 : -1;
                if (dist[r][c] == 0) queue.add(new int[] {r, c});
            }
        }
        int base = 0;  // the largest distance in the grid as it stands
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1];
            if (dist[r][c] > base) base = dist[r][c];  // the queue hands out the nearest cells first
            for (int dr = -1; dr <= 1; dr++) {
                for (int dc = -1; dc <= 1; dc++) {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] < 0) {
                        dist[nr][nc] = dist[r][c] + 1;
                        queue.add(new int[] {nr, nc});
                    }
                }
            }
        }
        int[] rowMax = new int[n];
        int[] colMax = new int[n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                rowMax[r] = Math.max(rowMax[r], dist[r][c]);
                colMax[c] = Math.max(colMax[c], dist[r][c]);
            }
        }
        int[][] zeros = new int[n + 1][n + 1];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                zeros[r + 1][c + 1] = zeros[r][c + 1] + zeros[r + 1][c] - zeros[r][c] + (grid[r][c] == 0 ? 1 : 0);
            }
        }
        int lo = 0, hi = base;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (feasible(mid, base, n, rowMax, colMax, zeros)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private boolean feasible(int limit, int base, int n, int[] rowMax, int[] colMax, int[][] zeros) {
        if (limit >= base) return true;
        int rFirst = -1, rLast = -1, cFirst = -1, cLast = -1;
        for (int r = 0; r < n; r++) {
            if (rowMax[r] > limit) {
                if (rFirst < 0) rFirst = r;
                rLast = r;
            }
        }
        for (int c = 0; c < n; c++) {
            if (colMax[c] > limit) {
                if (cFirst < 0) cFirst = c;
                cLast = c;
            }
        }
        int loR = Math.max(0, rLast - limit), hiR = Math.min(n - 1, rFirst + limit);
        int loC = Math.max(0, cLast - limit), hiC = Math.min(n - 1, cFirst + limit);
        if (loR > hiR || loC > hiC) return false;
        int count = zeros[hiR + 1][hiC + 1] - zeros[loR][hiC + 1] - zeros[hiR + 1][loC] + zeros[loR][loC];
        return count > 0;
    }
}
