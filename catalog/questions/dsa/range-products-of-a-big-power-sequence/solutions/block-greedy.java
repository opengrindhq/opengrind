class Solution {
    // Sum of the exponents of the first `count` entries of the big sequence.
    private static long exponentSum(long count) {
        long used = 0; // entries held by the numbers 0 .. x-1
        long exps = 0; // exponent sum of those entries
        long ones = 0; // how many bits of x are set
        long posSum = 0; // sum of the positions of those bits
        long x = 0; // every number below x is passed
        // Jump over the biggest block of numbers that still fits in count, then the next size down.
        for (int b = 50; b >= 0; b--) {
            long size = 1L << b;
            // The block is x .. x + size - 1. All its numbers have x's bits, and each of the b lower
            // bits is set in half of them.
            long blockLen = ones * size + b * size / 2;
            if (used + blockLen <= count) {
                long half = size / 2;
                long lowExps = b * (b - 1) / 2; // the exponents 0 to b - 1, added up
                long added = posSum * size + lowExps * half;
                exps += added;
                used += blockLen;
                ones += 1;
                posSum += b;
                x += size;
            }
        }
        // What is left comes from the power list of x itself, smallest power first.
        long remaining = count - used;
        for (int bit = 0; bit <= 50 && remaining > 0; bit++) {
            if (((x >> bit) & 1) == 1) {
                exps += bit;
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
            long start = queries[i][0], end = queries[i][1], mod = queries[i][2];
            // Every entry is a power of two, so the product is 2 raised to the sum of the exponents.
            long upToEnd = exponentSum(end + 1);
            long beforeStart = exponentSum(start);
            long e = upToEnd - beforeStart;
            answer[i] = (int) powMod(2, e, mod);
        }
        return answer;
    }
}
