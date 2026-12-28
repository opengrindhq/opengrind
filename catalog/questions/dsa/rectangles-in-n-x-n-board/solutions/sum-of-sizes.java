class Solution {
    public int countNonSquareRectangles(int n) {
        long MOD = 1000000007L;
        long total = 0;
        for (int h = 1; h <= n; h++) {
            for (int w = 1; w <= n; w++) {
                if (h != w) {
                    long down = n - h + 1;
                    long across = n - w + 1;
                    long places = down * across;
                    total += places;
                }
            }
        }
        return (int) (total % MOD);
    }
}
