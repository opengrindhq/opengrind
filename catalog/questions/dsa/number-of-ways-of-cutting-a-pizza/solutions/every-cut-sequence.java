class Solution {
    private static final long MOD = 1000000007L;
    private String[] pizza;
    private int rows, cols;

    // Apples in rows [r1, r2) and columns [c1, c2), counted cell by cell.
    private int apples(int r1, int c1, int r2, int c2) {
        int held = 0;
        for (int r = r1; r < r2; r++)
            for (int c = c1; c < c2; c++)
                if (pizza[r].charAt(c) == 'A') held++;
        return held;
    }

    // Ways to cut the piece from row r, column c down to the bottom-right corner into `pieces` pieces.
    // Nothing is remembered, so the same corner is worked out again and again.
    private long count(int r, int c, int pieces) {
        if (pieces == 1) return apples(r, c, rows, cols) > 0 ? 1 : 0;
        long total = 0;
        String side = "top";
        for (int x = r + 1; x < rows; x++) {
            int taken = x - r;
            int strip = apples(r, c, x, cols);
            long found = strip > 0 ? count(x, c, pieces - 1) : 0;
            long sofar = total + found;
            total = sofar;
        }
        side = "left";
        for (int y = c + 1; y < cols; y++) {
            int taken = y - c;
            int strip = apples(r, c, rows, y);
            long found = strip > 0 ? count(r, y, pieces - 1) : 0;
            long sofar = total + found;
            total = sofar;
        }
        return total % MOD;
    }

    public int ways(String[] pizza, int k) {
        this.pizza = pizza;
        rows = pizza.length;
        cols = pizza[0].length();
        long answer = count(0, 0, k);
        return (int) answer;
    }
}
