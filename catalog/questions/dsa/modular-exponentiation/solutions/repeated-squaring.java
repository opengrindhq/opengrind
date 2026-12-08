class Solution {
    public int modPow(int x, int n, int m) {
        long mod = m;
        long result = 1 % mod;
        long base = x % mod;
        while (n > 0) {
            if ((n & 1) == 1) result = result * base % mod;
            base = base * base % mod;
            n >>= 1;
        }
        return (int) result;
    }
}
