class Solution {
    public int preimageSizeFZF(int k) {
        long lo = 0, hi = 5L * k;
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            long zeroes = trailingZeroes(mid);
            if (zeroes < k) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return trailingZeroes(lo) == k ? 5 : 0;
    }

    private long trailingZeroes(long x) {
        long total = 0;
        while (x > 0) {
            x /= 5;  // multiples of 5, then of 25, then of 125
            total += x;
        }
        return total;
    }
}
