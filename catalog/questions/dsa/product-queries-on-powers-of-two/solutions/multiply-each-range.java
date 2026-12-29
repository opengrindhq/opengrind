class Solution {
    public int[] productQueries(int n, int[][] queries) {
        final long MOD = 1_000_000_007L;
        // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
        List<Integer> powers = new ArrayList<>();
        for (int i = 0; (n >> i) > 0; i++) {
            if (((n >> i) & 1) == 1) powers.add(1 << i);
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            long product = 1;
            for (int j = left; j <= right; j++) {
                int power = powers.get(j);
                product = product * power % MOD;
            }
            answers[q] = (int) product;
        }
        return answers;
    }
}
