class Solution {
    public int countNonSquareRectangles(int n) {
        long MOD = 1000000007L;
        long pairs = (long) n * (n + 1) / 2;
        long total = pairs * pairs % MOD;
        long squares = (long) n * (n + 1) * (2L * n + 1) / 6 % MOD;
        return (int) ((total - squares + MOD) % MOD);
    }
}
