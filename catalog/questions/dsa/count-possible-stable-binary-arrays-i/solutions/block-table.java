class Solution {
    public int numberOfStableArrays(int zero, int one, int limit) {
        final long MOD = 1000000007L;
        long[][] end0 = new long[zero + 1][one + 1];
        long[][] end1 = new long[zero + 1][one + 1];
        long[][] col1 = new long[zero + 1][one + 1];
        long[][] row0 = new long[zero + 1][one + 1];
        for (int i = 0; i <= zero; i++) {
            for (int j = 0; j <= one; j++) {
                if (i > 0) {
                    int back = Math.min(i, limit);
                    long s = col1[i - 1][j] - (i - back - 1 >= 0 ? col1[i - back - 1][j] : 0);
                    if (j == 0 && i <= limit) s += 1;
                    end0[i][j] = ((s % MOD) + MOD) % MOD;
                }
                if (j > 0) {
                    int back = Math.min(j, limit);
                    long s = row0[i][j - 1] - (j - back - 1 >= 0 ? row0[i][j - back - 1] : 0);
                    if (i == 0 && j <= limit) s += 1;
                    end1[i][j] = ((s % MOD) + MOD) % MOD;
                }
                col1[i][j] = ((i > 0 ? col1[i - 1][j] : 0) + end1[i][j]) % MOD;
                row0[i][j] = ((j > 0 ? row0[i][j - 1] : 0) + end0[i][j]) % MOD;
            }
        }
        return (int) ((end0[zero][one] + end1[zero][one]) % MOD);
    }
}
