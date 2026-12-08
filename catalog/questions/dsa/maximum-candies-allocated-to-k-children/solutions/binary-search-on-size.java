class Solution {
    public int maximumCandies(int[] candies, long k) {
        long lo = 0, hi = 0;
        for (int c : candies) hi = Math.max(hi, c);
        while (lo < hi) {
            long mid = (lo + hi + 1) / 2;
            long piles = 0;
            for (int c : candies) piles += c / mid;
            if (piles >= k) lo = mid;
            else hi = mid - 1;
        }
        return (int) lo;
    }
}
