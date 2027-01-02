class Solution {
    public int countRollSequences(int n) {
        final long MOD = 1000000007L;
        if (n == 1) return 6;
        // allowed[x][y]: 1 when roll y may come right after roll x
        long[][] allowed = new long[7][7];
        for (int x = 1; x <= 6; x++) {
            for (int y = 1; y <= 6; y++) {
                int a = x, b = y;
                while (b != 0) {
                    int t = a % b;
                    a = b;
                    b = t;
                }
                if (x != y && a == 1) allowed[x][y] = 1;
            }
        }
        // pairs[x][y]: sequences whose last two rolls are x, then y
        long[][] pairs = allowed;
        for (int length = 3; length <= n; length++) {
            long[] col = new long[7];
            for (int y = 1; y <= 6; y++) {
                for (int x = 1; x <= 6; x++) col[y] = (col[y] + pairs[x][y]) % MOD;
            }
            long[][] nxt = new long[7][7];
            for (int y = 1; y <= 6; y++) {
                for (int w = 1; w <= 6; w++) {
                    if (allowed[y][w] == 1) nxt[y][w] = ((col[y] - pairs[w][y]) % MOD + MOD) % MOD;
                }
            }
            pairs = nxt;
        }
        long total = 0;
        for (int x = 1; x <= 6; x++) {
            for (int y = 1; y <= 6; y++) total = (total + pairs[x][y]) % MOD;
        }
        return (int) total;
    }
}
