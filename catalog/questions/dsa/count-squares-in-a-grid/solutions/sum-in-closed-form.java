class Solution {
    public int[] countSquares(int[][] sizes) {
        final long MOD = 1000000007L;
        final long INV6 = 166666668L;
        int[] answers = new int[sizes.length];
        for (int i = 0; i < sizes.length; i++) {
            long a = sizes[i][0];
            long b = sizes[i][1];
            long s = Math.min(a, b);
            long ones = (s * (s - 1) / 2) % MOD;
            long squares = ((s - 1) % MOD) * (s % MOD) % MOD * ((2 * s - 1) % MOD) % MOD * INV6 % MOD;
            long term1 = (s % MOD) * (a % MOD) % MOD * (b % MOD) % MOD;
            long term2 = ((a + b) % MOD) * ones % MOD;
            long total = ((term1 - term2 + squares) % MOD + MOD) % MOD;
            answers[i] = (int) total;
        }
        return answers;
    }
}
