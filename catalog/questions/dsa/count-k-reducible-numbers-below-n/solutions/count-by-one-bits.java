class Solution {
    public int countKReducibleNumbers(String s, int k) {
        final long MOD = 1000000007L;
        int L = s.length();
        // steps[c]: steps a count c needs to reach 1 (1 needs none).
        int[] steps = new int[L + 1];
        for (int c = 2; c <= L; c++) {
            steps[c] = 1 + steps[Integer.bitCount(c)];
        }
        // Pascal's triangle of binomial coefficients, modulo MOD.
        long[][] C = new long[L + 1][L + 1];
        for (int i = 0; i <= L; i++) {
            C[i][0] = 1;
            for (int j = 1; j <= i; j++) C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD;
        }
        long[] counts = new long[L + 1];
        int ones = 0;
        for (int i = 0; i < L; i++) {
            if (s.charAt(i) == '1') {
                int rest = L - i - 1;
                for (int t = 0; t <= rest; t++) counts[ones + t] = (counts[ones + t] + C[rest][t]) % MOD;
                ones++;
            }
        }
        long ans = 0;
        for (int c = 1; c <= L; c++) {
            if (steps[c] <= k - 1) ans = (ans + counts[c]) % MOD;
        }
        return (int) ans;
    }
}
