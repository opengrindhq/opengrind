class Solution {
    public int maxLength(int[] ribbons, int k) {
        int lo = 0, hi = 0;
        for (int r : ribbons) hi = Math.max(hi, r);
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            if (pieces(ribbons, mid) >= k) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo;
    }

    private long pieces(int[] ribbons, int x) {
        long total = 0;
        for (int r : ribbons) total += r / x;
        return total;
    }
}
