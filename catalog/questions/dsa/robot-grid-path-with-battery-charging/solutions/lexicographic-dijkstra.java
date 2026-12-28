class Solution {
    private record Try(int nr, int nc, int[] nxt, int[] before) {}

    public int[] minCostRoute(char[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int sr = 0, sc = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 'S') { sr = r; sc = c; }
            }
        }
        int[][][] best = new int[rows][cols][]; // the smallest {charges, battery, moves} to each cell
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> compareCost(a, b));
        best[sr][sc] = new int[]{0, 0, 0};
        heap.add(new int[]{0, 0, 0, sr, sc}); // the three costs, then row and column
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        while (!heap.isEmpty()) {
            int[] cost = heap.poll();
            int r = cost[3], c = cost[4];
            List<Try> tried = new ArrayList<>(); // only for the pictures: the neighbours looked at from here
            if (compareCost(cost, best[r][c]) > 0) continue;
            int charges = cost[0], battery = cost[1], moves = cost[2];
            if (grid[r][c] == 'T') return new int[]{charges, battery, moves};
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                int[] nxt = grid[nr][nc] == 'C'
                    ? new int[]{charges + 1, battery, moves + 1, nr, nc}
                    : new int[]{charges, battery + 1, moves + 1, nr, nc};
                tried.add(new Try(nr, nc, nxt, best[nr][nc]));
                if (best[nr][nc] == null || compareCost(nxt, best[nr][nc]) < 0) {
                    best[nr][nc] = nxt;
                    heap.add(nxt);
                }
            }
        }
        return new int[0];
    }

    // Compares the three costs left to right, so the first number that differs decides.
    private static int compareCost(int[] a, int[] b) {
        for (int i = 0; i < 3; i++) {
            if (a[i] != b[i]) return Integer.compare(a[i], b[i]);
        }
        return 0;
    }
}
