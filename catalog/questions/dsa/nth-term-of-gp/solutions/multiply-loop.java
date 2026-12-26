class Solution {
    public int nthTerm(int n, int a, int r) {
        long mod = 1000000007L;
        long value = a % mod;
        for (int i = 0; i < n - 1; i++) {
            value = value * r % mod;
        }
        return (int) value;
    }
}
