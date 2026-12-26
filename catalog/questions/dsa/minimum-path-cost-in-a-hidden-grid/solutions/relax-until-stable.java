class Solution {
    private static final int[] DX = {-1, 1, 0, 0};
    private static final int[] DY = {0, 0, -1, 1};
    private static final char[] DIR = {'U', 'D', 'L', 'R'};
    private static final char[] BACK = {'D', 'U', 'R', 'L'};

    public int minCost(GridMaster master) {
        Map<Integer, Integer> cost = new HashMap<>();
        Set<Integer> seen = new HashSet<>();
        seen.add(key(0, 0));
        int target = master.isTarget() ? key(0, 0) : Integer.MIN_VALUE;
        // Each frame: x, y, the next direction to try, and the direction that steps back out (-1 at the start).
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[] {0, 0, 0, -1});
        while (!stack.isEmpty()) {
            int[] f = stack.peek();
            if (f[2] == 4) {
                stack.pop();
                if (f[3] >= 0) master.move(BACK[f[3]]);
                continue;
            }
            int k = f[2]++;
            int nx = f[0] + DX[k];
            int ny = f[1] + DY[k];
            if (!seen.add(key(nx, ny))) continue;
            if (master.canMove(DIR[k])) {
                cost.put(key(nx, ny), master.move(DIR[k]));
                if (master.isTarget()) target = key(nx, ny);
                stack.push(new int[] {nx, ny, 0, k});
            }
        }
        if (target == Integer.MIN_VALUE) return -1;

        // Sweep the mapped cells again and again until a full sweep lowers nothing.
        Map<Integer, Integer> dist = new HashMap<>();
        dist.put(key(0, 0), 0);
        boolean changed = true;
        while (changed) {
            changed = false;
            // A copy, so one sweep offers the costs as they stood when it began.
            List<int[]> known = new ArrayList<>();
            for (Map.Entry<Integer, Integer> e : dist.entrySet()) known.add(new int[] {e.getKey(), e.getValue()});
            for (int[] entry : known) {
                int x = entry[0] / 1000 - 300;
                int y = entry[0] % 1000 - 300;
                int best = entry[1];
                for (int k = 0; k < 4; k++) {
                    int cell = key(x + DX[k], y + DY[k]);
                    Integer c = cost.get(cell);
                    if (c == null) continue;
                    if (best + c < dist.getOrDefault(cell, Integer.MAX_VALUE)) {
                        dist.put(cell, best + c);
                        changed = true;
                    }
                }
            }
        }
        return dist.getOrDefault(target, -1);
    }

    private static int key(int x, int y) {
        return (x + 300) * 1000 + (y + 300);
    }
}
