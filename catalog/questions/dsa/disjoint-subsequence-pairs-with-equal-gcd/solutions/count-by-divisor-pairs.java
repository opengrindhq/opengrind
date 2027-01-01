class Solution {
    private static final long MOD = 1000000007L;

    public int subsequencePairCount(int[] nums) {
        int n = nums.length;
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        long[] freq = new long[top + 1];
        for (int x : nums) freq[x]++;
        long[] multiples = new long[top + 1];
        for (int d = 1; d <= top; d++)
            for (int m = d; m <= top; m += d) multiples[d] += freq[m];
        long[] pow2 = new long[n + 1];
        long[] pow3 = new long[n + 1];
        pow2[0] = 1;
        pow3[0] = 1;
        for (int i = 1; i <= n; i++) {
            pow2[i] = pow2[i - 1] * 2 % MOD;
            pow3[i] = pow3[i - 1] * 3 % MOD;
        }
        // Mobius values up to top, from the divisor-sum identity.
        int[] mu = new int[top + 1];
        mu[1] = 1;
        for (int i = 1; i <= top; i++)
            for (int j = 2 * i; j <= top; j += i) mu[j] -= mu[i];

        long total = 0;
        for (int g = 1; g <= top; g++) {
            int lim = top / g;
            for (int k = 1; k <= lim; k++) {
                if (mu[k] == 0) continue;
                for (int l = 1; l <= lim; l++) {
                    if (mu[l] == 0) continue;
                    int a = g * k, b = g * l;
                    int sign = mu[k] * mu[l];
                    long part = pairs(a, b, multiples, pow2, pow3, top);
                    total = ((total + sign * part) % MOD + MOD) % MOD;
                }
            }
        }
        return (int) total;
    }

    private static long pairs(int a, int b, long[] multiples, long[] pow2, long[] pow3, int top) {
        long ca = multiples[a], cb = multiples[b];
        long l = (long) a / gcd(a, b) * b;
        long both = l <= top ? multiples[(int) l] : 0;
        long ways = pow3[(int) both] * pow2[(int) (ca - both)] % MOD * pow2[(int) (cb - both)] % MOD;
        long r = (ways - pow2[(int) ca] - pow2[(int) cb] + 1) % MOD;
        return (r + MOD) % MOD;
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
