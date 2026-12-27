class Solution {
    private static final long SIZE = 1000000;

    // A cell is stored as one number, x * SIZE + y.
    public boolean isEscapePossible(int[][] blocked, int[] source, int[] target) {
        Set<Long> walls = new HashSet<>();
        for (int[] cell : blocked) walls.add(cell[0] * SIZE + cell[1]);
        long start = source[0] * SIZE + source[1];
        long goal = target[0] * SIZE + target[1];
        Set<Long> seen = new HashSet<>();
        Deque<Long> todo = new ArrayDeque<>();
        seen.add(start);
        todo.add(start);
        int[] dx = {1, -1, 0, 0}, dy = {0, 0, 1, -1};
        while (!todo.isEmpty()) {
            long cell = todo.poll();
            if (cell == goal) return true;
            long x = cell / SIZE, y = cell % SIZE;
            for (int d = 0; d < 4; d++) {
                long nx = x + dx[d], ny = y + dy[d];
                if (nx < 0 || ny < 0 || nx >= SIZE || ny >= SIZE) continue;
                long next = nx * SIZE + ny;
                if (walls.contains(next) || seen.contains(next)) continue;
                seen.add(next);
                todo.add(next);
            }
        }
        return false;
    }
}
