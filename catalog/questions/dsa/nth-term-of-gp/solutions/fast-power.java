class Solution {
    public int nthTerm(int n, int a, int r) {
        long mod = 1000000007L;
        long result = 1;
        long base = r % mod;
        long exponent = n - 1;
        while (exponent > 0) {
            if ((exponent & 1) == 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            exponent >>= 1;
        }
        return (int) ((a % mod) * result % mod);
    }
}
