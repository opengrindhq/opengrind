class Solution {
    // Sum of the exponents of the first `count` entries of the big sequence.
    private static long exponentSum(long count) {
        long x = 0, used = 0, exps = 0, ones = 0, posSum = 0;
        for (int b = 50; b >= 0; b--) {
            long half = (1L << b) >> 1;
            long blockLen = (ones << b) + b * half;
            if (used + blockLen <= count) {
                exps += (posSum << b) + half * (b * (b - 1) / 2);
                used += blockLen;
                x |= 1L << b;
                ones++;
                posSum += b;
            }
        }
        long remaining = count - used;
        for (int b = 0; b <= 50 && remaining > 0; b++) {
            if (((x >> b) & 1) == 1) {
                exps += b;
                remaining--;
            }
        }
        return exps;
    }

    private static long powMod(long base, long e, long mod) {
        long result = 1 % mod, b = base % mod;
        while (e > 0) {
            if ((e & 1) == 1) {
                result = result * b % mod;
            }
            b = b * b % mod;
            e >>= 1;
        }
        return result;
    }

    public int[] findProductsOfElements(long[][] queries) {
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            long e = exponentSum(queries[i][1] + 1) - exponentSum(queries[i][0]);
            answer[i] = (int) powMod(2, e, queries[i][2]);
        }
        return answer;
    }
}
