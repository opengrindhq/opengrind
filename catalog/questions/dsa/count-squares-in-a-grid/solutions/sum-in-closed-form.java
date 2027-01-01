class Solution {
    public int[] countSquares(int[][] sizes) {
        final long MOD = 1000000007L;
        final long INV6 = 166666668L;  // 6 * INV6 leaves 1 when divided by MOD
        int[] answers = new int[sizes.length];
        for (int i = 0; i < sizes.length; i++) {
            long n = sizes[i][0], m = sizes[i][1];
            long shorter = Math.min(n, m);
            long full = n * m % MOD * shorter % MOD;
            long lines = shorter * (shorter - 1) / 2 % MOD;
            long taken = (n + m) % MOD * lines % MOD;
            long corners = (shorter - 1) * shorter % MOD * ((2 * shorter - 1) % MOD) % MOD * INV6 % MOD;
            long total = (full - taken + corners + MOD) % MOD;
            answers[i] = (int) total;
        }
        return answers;
    }
}
