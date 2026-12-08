class Solution {
    public int shortestDistance(int[][] maze, int[] start, int[] destination) {
        int rows = maze.length, cols = maze[0].length;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        Map<Integer, Integer> best = new HashMap<>();
        // Each entry is {distance, row, column}; the cheapest one comes out first.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> a[0] - b[0]);
        best.put(start[0] * cols + start[1], 0);
        heap.add(new int[] {0, start[0], start[1]});
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int dist = top[0], r = top[1], c = top[2];
            if (r == destination[0] && c == destination[1]) return dist;
            if (dist > best.get(r * cols + c)) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r, nc = c, cells = 0;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols
                        && maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                    cells++;
                }
                // A roll costs the number of cells it covers.
                int key = nr * cols + nc;
                if (cells > 0 && (!best.containsKey(key) || dist + cells < best.get(key))) {
                    best.put(key, dist + cells);
                    heap.add(new int[] {dist + cells, nr, nc});
                }
            }
        }
        return -1;
    }
}
