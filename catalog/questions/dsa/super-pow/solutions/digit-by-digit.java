class Solution {
    public int superPow(int a, int[] b) {
        long base = a % 1337;
        long result = 1;
        for (int digit : b) {
            result = powMod(result, 10, 1337) * powMod(base, digit, 1337) % 1337;
        }
        return (int) result;
    }

    private long powMod(long x, long e, long m) {
        long r = 1;
        x %= m;
        while (e > 0) {
            if ((e & 1) == 1) r = r * x % m;
            x = x * x % m;
            e >>= 1;
        }
        return r;
    }
}
