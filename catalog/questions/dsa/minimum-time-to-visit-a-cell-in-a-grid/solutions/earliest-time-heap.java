import java.util.*;

class Solution {
    public int minimumTime(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        // If both neighbours of the start are still closed at second 1, there is nowhere to step.
        if (grid[0][1] > 1 && grid[1][0] > 1) return -1;
        // The earliest second you can stand on each cell.
        int[][] best = new int[m][n];
        for (int[] row : best) Arrays.fill(row, Integer.MAX_VALUE);
        best[0][0] = 0;
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        heap.add(new int[]{0, 0, 0});
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        while (!heap.isEmpty()) {
            int[] cur = heap.poll();
            int t = cur[0], r = cur[1], c = cur[2];
            List<int[]> found = new ArrayList<>(); // the cells given a second from here: row, column, step, opens, arrive
            if (t > best[r][c]) continue;
            if (r == m - 1 && c == n - 1) return t;
            int step = t + 1; // the first second you could step to a neighbour
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
                int opens = grid[nr][nc], arrive = step;
                // Stepping back and forth costs two seconds at a time, so a closed cell is
                // entered when it opens if that is an even wait, and one second later if not.
                if (opens > step) arrive = (opens - step) % 2 == 0 ? opens : opens + 1;
                if (arrive < best[nr][nc]) {
                    found.add(new int[]{nr, nc, step, opens, arrive});
                    best[nr][nc] = arrive;
                    heap.add(new int[]{arrive, nr, nc});
                }
            }
        }
        return -1;
    }
}
