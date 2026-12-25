class Solution {
    // A route: its distance, its letters and the cell where it ends.
    static class State {
        final int dist, r, c;
        final String letters;

        State(int dist, String letters, int r, int c) {
            this.dist = dist;
            this.letters = letters;
            this.r = r;
            this.c = c;
        }
    }

    // The shorter route comes first, then the one with the smaller letters.
    static int compare(State a, State b) {
        return a.dist != b.dist ? Integer.compare(a.dist, b.dist) : a.letters.compareTo(b.letters);
    }

    public String shortestInstructions(int[][] maze, int[] ball, int[] hole) {
        int rows = maze.length, cols = maze[0].length;
        String rolls = "dlru";
        int[] dr = {1, 0, 0, -1};
        int[] dc = {0, -1, 1, 0};
        State[][] best = new State[rows][cols]; // the best route found so far to each cell, null for none
        PriorityQueue<State> heap = new PriorityQueue<>((a, b) -> compare(a, b));
        best[ball[0]][ball[1]] = new State(0, "", ball[0], ball[1]);
        heap.add(best[ball[0]][ball[1]]);
        while (!heap.isEmpty()) {
            State top = heap.poll();
            int dist = top.dist, r = top.r, c = top.c;
            String letters = top.letters;
            List<State> found = new ArrayList<>(); // the better routes the rolls from here find
            if (best[r][c] != top) continue; // a better route here replaced this one
            if (r == hole[0] && c == hole[1]) return letters;
            for (int k = 0; k < 4; k++) {
                int nr = r, nc = c, cells = 0;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols
                        && maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                    cells++;
                    if (nr == hole[0] && nc == hole[1]) break; // the ball drops into the hole, so the roll ends here
                }
                int total = dist + cells;
                String route = letters + rolls.charAt(k);
                State next = new State(total, route, nr, nc);
                if (cells > 0 && (best[nr][nc] == null || compare(next, best[nr][nc]) < 0)) {
                    found.add(next);
                    best[nr][nc] = next;
                    heap.add(next);
                }
            }
        }
        return "impossible";
    }
}
