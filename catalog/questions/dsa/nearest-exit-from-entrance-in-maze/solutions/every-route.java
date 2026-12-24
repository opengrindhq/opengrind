class Solution {
    // A cell in a route is stored as row * cols + col.
    private record Entry(int r, int c, int steps, Set<Integer> route) {}

    public int nearestExit(char[][] maze, int[] entrance) {
        // Walk every route that never revisits a cell, and keep the shortest one that ends at an exit.
        int rows = maze.length, cols = maze[0].length;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int best = -1;
        Deque<Entry> stack = new ArrayDeque<>();
        stack.push(new Entry(entrance[0], entrance[1], 0, Set.of(entrance[0] * cols + entrance[1])));
        while (!stack.isEmpty()) {
            Entry cur = stack.pop();
            int r = cur.r(), c = cur.c(), steps = cur.steps();
            Set<Integer> route = cur.route();
            if (steps > 0 && (r == 0 || r == rows - 1 || c == 0 || c == cols - 1)) {
                if (best == -1 || steps < best) best = steps;
                continue;
            }
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && maze[nr][nc] == '.' && !route.contains(nr * cols + nc)) {
                    Set<Integer> longer = new HashSet<>(route);
                    longer.add(nr * cols + nc);
                    stack.push(new Entry(nr, nc, steps + 1, longer));
                }
            }
        }
        return best;
    }
}
