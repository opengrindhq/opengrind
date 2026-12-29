class Solution {
    public int binomialMod(int n, int r, int p) {
        long mod = p;
        int k = Math.min(r, n - r);
        long top = 1, bottom = 1;
        for (int i = 1; i <= k; i++) {
            long factor = n - k + i;
            long product = top * factor;
            top = product % mod;
            bottom = bottom * i % mod;
        }
        // mod is prime, so bottom^(mod-2) undoes a multiplication by bottom.
        long inv = 1, base = bottom;
        long copies = mod - 2;
        long e = copies;
        while (e > 0) {
            if (e % 2 == 1) {
                long joined = inv * base;
                inv = joined % mod;
            }
            long square = base * base;
            base = square % mod;
            e /= 2;
        }
        long undone = top * inv;
        return (int) (undone % mod);
    }
}
