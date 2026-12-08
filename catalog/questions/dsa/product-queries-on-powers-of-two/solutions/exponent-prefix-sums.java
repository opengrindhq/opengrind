class Solution {
    public int[] productQueries(int n, int[][] queries) {
        final long MOD = 1_000_000_007L;
        // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
        List<Long> totals = new ArrayList<>();
        totals.add(0L);
        for (int i = 0; (n >> i) > 0; i++) {
            if (((n >> i) & 1) == 1) totals.add(totals.get(totals.size() - 1) + i);
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            long exponent = totals.get(queries[q][1] + 1) - totals.get(queries[q][0]);
            long result = 1, base = 2;
            while (exponent > 0) {
                if ((exponent & 1) == 1) result = result * base % MOD;
                base = base * base % MOD;
                exponent >>= 1;
            }
            answers[q] = (int) result;
        }
        return answers;
    }
}
