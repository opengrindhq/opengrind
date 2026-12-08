class Solution {
    public String shortestInstructions(int[][] maze, int[] ball, int[] hole) {
        int rows = maze.length, cols = maze[0].length;
        int[] dr = {1, 0, 0, -1};
        int[] dc = {0, -1, 1, 0};
        String letter = "dlru";
        // Each entry is {distance, cell row, cell column, letters}; the queue takes the shortest, then the smallest letters.
        PriorityQueue<Object[]> heap = new PriorityQueue<>((a, b) -> {
            int byDist = Integer.compare((int) a[0], (int) b[0]);
            return byDist != 0 ? byDist : ((String) a[3]).compareTo((String) b[3]);
        });
        Map<Integer, Object[]> best = new HashMap<>();
        best.put(ball[0] * cols + ball[1], new Object[] {0, ball[0], ball[1], ""});
        heap.add(new Object[] {0, ball[0], ball[1], ""});
        while (!heap.isEmpty()) {
            Object[] top = heap.poll();
            int dist = (int) top[0], r = (int) top[1], c = (int) top[2];
            String letters = (String) top[3];
            Object[] current = best.get(r * cols + c);
            if (dist != (int) current[0] || !letters.equals(current[3])) continue;
            if (r == hole[0] && c == hole[1]) return letters;
            for (int k = 0; k < 4; k++) {
                int nr = r, nc = c, cells = 0;
                while (nr + dr[k] >= 0 && nr + dr[k] < rows && nc + dc[k] >= 0 && nc + dc[k] < cols
                        && maze[nr + dr[k]][nc + dc[k]] == 0) {
                    nr += dr[k];
                    nc += dc[k];
                    cells++;
                    // Rolling over the hole drops the ball in it, so the roll ends there.
                    if (nr == hole[0] && nc == hole[1]) break;
                }
                if (cells == 0) continue;
                int nd = dist + cells;
                String nl = letters + letter.charAt(k);
                int key = nr * cols + nc;
                Object[] old = best.get(key);
                if (old == null || nd < (int) old[0] || (nd == (int) old[0] && nl.compareTo((String) old[3]) < 0)) {
                    Object[] state = {nd, nr, nc, nl};
                    best.put(key, state);
                    heap.add(state);
                }
            }
        }
        return "impossible";
    }
}
