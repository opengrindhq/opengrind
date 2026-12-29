class Solution {
    public int countReachable(String s, int k) {
        final long MOD = 1_000_000_007L;
        long windows = s.length() - k + 1;
        long base = 2, result = 1, left = windows;
        while (left > 0) {
            if (left % 2 == 1) result = result * base % MOD;
            base = base * base % MOD;
            left /= 2;
        }
        return (int) result;
    }
}
