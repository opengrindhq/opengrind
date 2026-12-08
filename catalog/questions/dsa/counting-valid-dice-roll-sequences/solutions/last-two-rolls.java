class Solution {
    public int countRollSequences(int n) {
        final long MOD = 1000000007L;
        if (n == 1) return 6;
        long[][] pairs = new long[7][7];
        for (int x = 1; x <= 6; x++) {
            for (int y = 1; y <= 6; y++) {
                int a = x, b = y;
                while (b != 0) {
                    int t = a % b;
                    a = b;
                    b = t;
                }
                if (x != y && a == 1) pairs[x][y] = 1;
            }
        }
        for (int step = 0; step < n - 2; step++) {
            long[] col = new long[7];
            for (int y = 1; y <= 6; y++) {
                for (int x = 1; x <= 6; x++) col[y] = (col[y] + pairs[x][y]) % MOD;
            }
            long[][] next = new long[7][7];
            for (int y = 1; y <= 6; y++) {
                for (int w = 1; w <= 6; w++) {
                    int a = y, b = w;
                    while (b != 0) {
                        int t = a % b;
                        a = b;
                        b = t;
                    }
                    if (w != y && a == 1) next[y][w] = ((col[y] - pairs[w][y]) % MOD + MOD) % MOD;
                }
            }
            pairs = next;
        }
        long total = 0;
        for (int x = 1; x <= 6; x++) {
            for (int y = 1; y <= 6; y++) total = (total + pairs[x][y]) % MOD;
        }
        return (int) total;
    }
}
