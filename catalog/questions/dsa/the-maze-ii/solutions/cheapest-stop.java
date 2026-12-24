class Solution {
    public int shortestDistance(int[][] maze, int[] start, int[] destination) {
        int rows = maze.length, cols = maze[0].length;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        final int INF = Integer.MAX_VALUE;
        int[][] best = new int[rows][cols]; // the shortest distance found so far to each stop
        for (int[] row : best) Arrays.fill(row, INF);
        best[start[0]][start[1]] = 0;
        // Each entry is {distance, row, column}; the smallest distance comes out first.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> a[0] - b[0]);
        heap.add(new int[] {0, start[0], start[1]});
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int dist = top[0], r = top[1], c = top[2];
            List<int[]> found = new ArrayList<>(); // the rolls from here that find a shorter way: the stop, cells, new total, old total
            if (r == destination[0] && c == destination[1]) return dist;
            if (dist > best[r][c]) continue; // a shorter way here was already taken
            for (int k = 0; k < 4; k++) {
                int nr = r, nc = c, cells = 0;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols
                        && maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                    cells++;
                }
                int total = dist + cells; // a roll costs the number of cells it covers
                if (cells > 0 && total < best[nr][nc]) {
                    found.add(new int[] {nr, nc, cells, total, best[nr][nc]});
                    best[nr][nc] = total;
                    heap.add(new int[] {total, nr, nc});
                }
            }
        }
        return -1;
    }
}
