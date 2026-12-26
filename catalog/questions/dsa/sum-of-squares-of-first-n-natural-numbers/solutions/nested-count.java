class Solution {
    public long sumOfSquares(int n) {
        long total = 0;
        for (int i = 1; i <= n; i++) {
            for (int count = 0; count < i; count++) {
                total += i;
            }
        }
        return total;
    }
}
