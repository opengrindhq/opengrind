class Solution {
    public int nthMagicalNumber(int n, int a, int b) {
        final long MOD = 1_000_000_007L;
        long x = 0;
        int found = 0;
        while (true) {
            x++;
            long rest_a = x % a, rest_b = x % b;
            if (rest_a == 0 || rest_b == 0) {
                found++;  // once, even when both divide x
                if (found == n) {
                    return (int) (x % MOD);
                }
            }
        }
    }
}
