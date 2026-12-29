class Solution {
    private static final long MOD = 1000000007L;
    private int w, h, a, b;

    public int[] countPaths(int w, int h, int a, int b) {
        this.w = w;
        this.h = h;
        this.a = a;
        this.b = b;
        int[] answer = walk(0, 0, false);
        return answer;
    }

    // Of the paths from (x, y) to the end: how many there are, and how many visit (a, b).
    private int[] walk(int x, int y, boolean seen) {
        seen = seen || (x == a && y == b);
        if (x == w - 1) {
            int ended = y == 0 ? 1 : 0;  // only row 0 is the end
            return new int[]{ended, seen ? ended : 0};
        }
        long total = 0, through = 0;
        for (int step = -1; step <= 1; step++) {
            int nextY = y + step;
            if (nextY >= 0 && nextY < h) {
                int[] found = walk(x + 1, nextY, seen);
                total += found[0];
                through += found[1];
            }
        }
        return new int[]{(int) (total % MOD), (int) (through % MOD)};
    }
}
