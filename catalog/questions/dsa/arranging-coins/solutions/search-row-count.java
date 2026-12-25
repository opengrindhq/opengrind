class Solution {
    public int arrangeCoins(int n) {
        // The answer is at most 65,535 for these limits, so searching up to 100,000 always covers it.
        long low = 0, high = Math.min(n, 100000);
        while (low < high) {
            long mid = (low + high + 1) / 2;
            long needed = mid * (mid + 1) / 2;  // coins in rows 1 to mid
            if (needed <= n) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return (int) low;
    }
}
