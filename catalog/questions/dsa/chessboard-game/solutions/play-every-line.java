class Solution {
    private static final int[][] JUMPS = {{-2, 1}, {-2, -1}, {1, -2}, {-1, -2}};

    public List<String> winners(int[] xs, int[] ys) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < xs.length; i++) out.add(wins(xs[i], ys[i]) ? "First" : "Second");
        return out;
    }

    // true when the player about to move from (x, y) can force a win.
    private boolean wins(int x, int y) {
        List<int[]> moves = new ArrayList<>();
        for (int[] jump : JUMPS) {
            int dx = jump[0], dy = jump[1];
            if (x + dx >= 1 && x + dx <= 15 && y + dy >= 1 && y + dy <= 15) moves.add(jump);
        }
        boolean canWin = false;
        for (int[] move : moves) {
            int nx = x + move[0], ny = y + move[1];
            if (!wins(nx, ny)) {
                canWin = true;
                break;
            }
        }
        return canWin;
    }
}
