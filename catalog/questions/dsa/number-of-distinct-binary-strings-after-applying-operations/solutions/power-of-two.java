class Solution {
    public int countReachable(String s, int k) {
        long MOD = 1000000007L;
        long exponent = s.length() - k + 1;
        long result = 1, base = 2;
        while (exponent > 0) {
            if ((exponent & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exponent >>= 1;
        }
        return (int) result;
    }
}
