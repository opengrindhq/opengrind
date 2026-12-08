class Solution {
    public boolean isEscapePossible(int[][] blocked, int[] source, int[] target) {
        Set<Long> walls = new HashSet<>();
        for (int[] cell : blocked) walls.add((long) cell[0] * 1000000 + cell[1]);
        long s = (long) source[0] * 1000000 + source[1];
        long t = (long) target[0] * 1000000 + target[1];
        int first = reach(walls, s, t);
        if (first == 1) return true;
        if (first == 0) return false;
        return reach(walls, t, s) != 0;
    }

    // 1: the goal was reached. 0: the search ran out of cells, so the area is closed.
    // -1: the search hit the limit, so the area is open.
    private static int reach(Set<Long> walls, long from, long goal) {
        Set<Long> seen = new HashSet<>();
        Deque<Long> todo = new ArrayDeque<>();
        seen.add(from);
        todo.add(from);
        int[] dx = {1, -1, 0, 0}, dy = {0, 0, 1, -1};
        while (!todo.isEmpty()) {
            long cur = todo.poll();
            if (cur == goal) return 1;
            long x = cur / 1000000, y = cur % 1000000;
            for (int d = 0; d < 4; d++) {
                long nx = x + dx[d], ny = y + dy[d];
                if (nx < 0 || ny < 0 || nx >= 1000000 || ny >= 1000000) continue;
                long next = nx * 1000000 + ny;
                if (walls.contains(next) || seen.contains(next)) continue;
                seen.add(next);
                todo.add(next);
            }
            if (seen.size() >= 20000) return -1;
        }
        return 0;
    }
}
