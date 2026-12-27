class Solution {
    public List<List<Integer>> queensAttackTheKing(int[][] queens, int[] king) {
        Set<Integer> occupied = new HashSet<>();
        for (int[] q : queens) occupied.add(q[0] * 8 + q[1]);
        int kx = king[0], ky = king[1];
        List<List<Integer>> attackers = new ArrayList<>();
        for (int dx = -1; dx <= 1; dx++) {
            for (int dy = -1; dy <= 1; dy++) {
                if (dx == 0 && dy == 0) continue;
                int x = kx + dx, y = ky + dy;
                while (x >= 0 && x < 8 && y >= 0 && y < 8) {
                    if (occupied.contains(x * 8 + y)) {
                        attackers.add(Arrays.asList(x, y));
                        break;
                    }
                    x += dx;
                    y += dy;
                }
            }
        }
        return attackers;
    }
}
