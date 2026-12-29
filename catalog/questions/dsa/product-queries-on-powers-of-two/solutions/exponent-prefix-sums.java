class Solution {
    public int[] productQueries(int n, int[][] queries) {
        final long MOD = 1_000_000_007L;
        // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
        List<Integer> exponents = new ArrayList<>();
        for (int i = 0; (n >> i) > 0; i++) {
            int bit = (n >> i) & 1;
            if (bit == 1) exponents.add(i);
        }
        // totals[k] is the sum of the exponents of the first k powers.
        int[] totals = new int[exponents.size() + 1];
        for (int k = 0; k < exponents.size(); k++) totals[k + 1] = totals[k] + exponents.get(k);
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            int throughRight = totals[right + 1];
            int beforeLeft = totals[left];
            int exponent = throughRight - beforeLeft;
            answers[q] = (int) powerOfTwo(exponent, MOD);
        }
        return answers;
    }

    // 2^exponent modulo mod, squaring the base once for each bit of the exponent.
    private long powerOfTwo(int exponent, long mod) {
        long result = 1, base = 2;
        while (exponent > 0) {
            if ((exponent & 1) == 1) result = result * base % mod;
            base = base * base % mod;
            exponent >>= 1;
        }
        return result;
    }
}
