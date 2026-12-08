class Solution {
    public long distributeCandies(int n, int limit) {
        long total = n;
        long over = (long) limit + 1;
        return ways(total) - 3 * ways(total - over) + 3 * ways(total - 2 * over) - ways(total - 3 * over);
    }

    // Ways to give `total` candies to three children with no cap.
    private long ways(long total) {
        return total >= 0 ? (total + 2) * (total + 1) / 2 : 0;
    }
}
