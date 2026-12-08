class Solution {
    public int[] countPaths(int w, int h, int a, int b) {
        final long mod = 1000000007L;
        long[][] ways = new long[w][h], back = new long[w][h];
        ways[0][0] = 1;
        for (int x = 1; x < w; x++) {
            for (int y = 0; y < h; y++) {
                long total = 0;
                for (int py = y - 1; py <= y + 1; py++)
                    if (py >= 0 && py < h) total += ways[x - 1][py];
                ways[x][y] = total % mod;
            }
        }
        back[w - 1][0] = 1;
        for (int x = w - 2; x >= 0; x--) {
            for (int y = 0; y < h; y++) {
                long total = 0;
                for (int ny = y - 1; ny <= y + 1; ny++)
                    if (ny >= 0 && ny < h) total += back[x + 1][ny];
                back[x][y] = total % mod;
            }
        }
        return new int[]{(int) ways[w - 1][0], (int) (ways[a][b] * back[a][b] % mod)};
    }
}
