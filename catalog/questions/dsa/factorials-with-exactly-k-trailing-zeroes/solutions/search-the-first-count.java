class Solution {
    public int preimageSizeFZF(int k) {
        long lo = 0, hi = 5L * k;
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            if (zeroes(mid) < k) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return zeroes(lo) == k ? 5 : 0;
    }

    private long zeroes(long x) {
        long total = 0;
        while (x > 0) {
            x /= 5;
            total += x;
        }
        return total;
    }
}
