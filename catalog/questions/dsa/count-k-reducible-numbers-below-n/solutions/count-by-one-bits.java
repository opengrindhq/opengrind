class Solution {
    public int countKReducibleNumbers(String s, int k) {
        final long MOD = 1000000007L;
        int L = s.length();
        int budget = k - 1; // a number above 1 spends one step becoming its count of 1 bits
        // steps[c]: steps a count c needs to reach 1 (1 needs none).
        int[] steps = new int[L + 1];
        for (int c = 2; c <= L; c++) {
            int after = Integer.bitCount(c);
            steps[c] = 1 + steps[after];
        }
        // C[i][j]: ways to fill i free places with exactly j ones, modulo MOD (binomial coefficients).
        long[][] C = new long[L + 1][L + 1];
        for (int i = 0; i <= L; i++) {
            C[i][0] = 1;
            for (int j = 1; j <= i; j++) C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD;
        }
        // counts[c]: numbers below n with exactly c ones. Where s has a 1, put a 0 there and let the places after it be free.
        long[] counts = new long[L + 1];
        int ones = 0; // ones in the digits of s kept so far
        for (int place = 0; place < L; place++) {
            char digit = s.charAt(place);
            int rest = L - place - 1;
            if (digit == '1') {
                for (int t = 0; t <= rest; t++) counts[ones + t] = (counts[ones + t] + C[rest][t]) % MOD;
                ones++;
            }
        }
        long total = 0;
        for (int row = 1; row <= L; row++) { // every number with this many ones shares one fate
            if (steps[row] <= budget) total = (total + counts[row]) % MOD;
        }
        return (int) total;
    }
}
