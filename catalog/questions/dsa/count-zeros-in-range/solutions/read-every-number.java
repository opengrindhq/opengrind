class Solution {
    public long countZeros(long n) {
        long total = 0;
        for (long x = 1; x <= n; x++) {
            long rest = x;
            while (rest > 0) {
                if (rest % 10 == 0) {
                    total += 1;
                }
                rest /= 10;
            }
        }
        return total;
    }
}
