class Solution {
    public int cheapestTripHome(int[] startPos, int[] homePos, int[] rowCosts, int[] colCosts) {
        int rows = rowCosts.length, cols = colCosts.length;
        int INF = Integer.MAX_VALUE;
        // best[r][c] is the cheapest known cost to reach that cell.
        int[][] best = new int[rows][cols];
        for (int[] line : best) Arrays.fill(line, INF);
        best[startPos[0]][startPos[1]] = 0;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        // Each entry is cost, row, column. The smallest cost comes out first.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        heap.add(new int[]{0, startPos[0], startPos[1]});
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int cost = top[0], r = top[1], c = top[2];
            if (r == homePos[0] && c == homePos[1]) return cost;
            // An older, dearer entry for a cell that was already taken.
            if (cost > best[r][c]) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                // A move up or down pays for the row it enters. A move left or right pays for the column.
                int price = nc == c ? rowCosts[nr] : colCosts[nc];
                int reach = cost + price;
                if (reach < best[nr][nc]) {
                    best[nr][nc] = reach;
                    heap.add(new int[]{reach, nr, nc});
                }
            }
        }
        return -1;
    }
}
