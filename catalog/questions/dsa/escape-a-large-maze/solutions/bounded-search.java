class Solution {
    private static final long SIZE = 1000000;
    private static final int LIMIT = 20000;  // a closed area made by 200 blocked cells holds fewer cells than this

    // A cell is stored as one number, x * SIZE + y.
    public boolean isEscapePossible(int[][] blocked, int[] source, int[] target) {
        Set<Long> walls = new HashSet<>();
        for (int[] cell : blocked) walls.add(cell[0] * SIZE + cell[1]);
        long s = source[0] * SIZE + source[1];
        long t = target[0] * SIZE + target[1];
        int first = reach(walls, s, t);
        if (first == 1) return true;
        if (first == 0) return false;
        return reach(walls, t, s) != 0;
    }

    // 1: the goal was reached. 0: the search ran out of cells, so the area is closed.
    // -1: the search hit LIMIT, so the area is open.
    private static int reach(Set<Long> walls, long start, long goal) {
        Set<Long> seen = new HashSet<>();
        Deque<Long> todo = new ArrayDeque<>();
        seen.add(start);
        todo.add(start);
        int[] dx = {1, -1, 0, 0}, dy = {0, 0, 1, -1};
        while (!todo.isEmpty()) {
            long cell = todo.poll();
            if (cell == goal) return 1;
            long x = cell / SIZE, y = cell % SIZE;
            for (int d = 0; d < 4; d++) {
                long nx = x + dx[d], ny = y + dy[d];
                if (nx < 0 || ny < 0 || nx >= SIZE || ny >= SIZE) continue;
                long next = nx * SIZE + ny;
                if (walls.contains(next) || seen.contains(next)) continue;
                seen.add(next);
                todo.add(next);
            }
            if (seen.size() >= LIMIT) return -1;
        }
        return 0;
    }
}
