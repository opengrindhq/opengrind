class Solution {
    public int maximumCandies(int[] candies, long k) {
        long lo = 0, hi = 0;  // lo is 0 (no size works yet) or a size that works
        for (int c : candies) hi = Math.max(hi, c);
        while (lo < hi) {
            long mid = (lo + hi + 1) / 2;  // rounded up, so mid is always above lo
            long shares = 0;
            for (int c : candies) shares += c / mid;
            if (shares >= k) {
                lo = mid;  // mid works; it may still be the largest, but no smaller size is
            } else {
                hi = mid - 1;  // mid gives too few, so every larger size does too
            }
        }
        return (int) lo;
    }
}
