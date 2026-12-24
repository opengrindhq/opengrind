class Solution {
    public int maxLength(int[] ribbons, int k) {
        int longest = 0;
        for (int r : ribbons) longest = Math.max(longest, r);
        // From the longest ribbon down: the first length that gives k pieces is the longest that does.
        for (int x = longest; x > 0; x--) {
            long total = 0;
            for (int r : ribbons) total += r / x;
            if (total >= k) return x;
        }
        return 0;
    }
}
