class Solution {
    public boolean canStopAt(int[][] maze, int[] start, int[] destination) {
        int rows = maze.length, cols = maze[0].length;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        Set<Integer> seen = new HashSet<>();
        Deque<int[]> todo = new ArrayDeque<>();
        todo.push(new int[] {start[0], start[1]});
        seen.add(start[0] * cols + start[1]);
        while (!todo.isEmpty()) {
            int[] cell = todo.pop();
            int r = cell[0], c = cell[1];
            List<int[]> ends = new ArrayList<>(); // where the four rolls from here stop
            if (r == destination[0] && c == destination[1]) return true;
            for (int k = 0; k < 4; k++) {
                // Roll until the next cell is a wall. Only the last empty cell is a stop.
                int nr = r, nc = c;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols
                        && maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                }
                ends.add(new int[] {nr, nc});
                if (seen.add(nr * cols + nc)) {
                    todo.push(new int[] {nr, nc});
                }
            }
        }
        return false;
    }
}
