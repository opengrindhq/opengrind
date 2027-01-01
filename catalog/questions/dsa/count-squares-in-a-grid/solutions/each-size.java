class Solution {
    public int[] countSquares(int[][] sizes) {
        final long MOD = 1000000007L;
        int[] answers = new int[sizes.length];
        for (int i = 0; i < sizes.length; i++) {
            long n = sizes[i][0], m = sizes[i][1];
            long shorter = Math.min(n, m);
            long total = 0;
            for (long k = 1; k <= shorter; k++) {
                long rows = n - k + 1;
                long columns = m - k + 1;
                long places = rows * columns;  // at most 10^18, so it fits in 64 bits
                total = (total + places) % MOD;
            }
            answers[i] = (int) total;
        }
        return answers;
    }
}
