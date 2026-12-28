class Solution {
    private int[][] price;

    public long sellingWood(int m, int n, int[][] prices) {
        price = new int[m + 1][n + 1];
        for (int[] p : prices) price[p[0]][p[1]] = p[2];
        return bestOf(m, n);
    }

    private long bestOf(int h, int w) {
        long value = price[h][w];  // sold whole, or worth nothing if nobody prices this shape
        // Cut across: a top piece i tall and a bottom piece h - i tall.
        for (int i = 1; i < h; i++) {
            long first = bestOf(i, w);
            long second = bestOf(h - i, w);
            long total = first + second;
            value = Math.max(value, total);
        }
        // Cut down: a left piece j wide and a right piece w - j wide.
        for (int j = 1; j < w; j++) {
            long first = bestOf(h, j);
            long second = bestOf(h, w - j);
            long total = first + second;
            value = Math.max(value, total);
        }
        return value;
    }
}
