class Solution {
    public long maximumTripletValue(int[] nums) {
        long best = 0, bestDiff = 0, largest = 0;
        for (int x : nums) {
            best = Math.max(best, bestDiff * x);
            bestDiff = Math.max(bestDiff, largest - x);
            largest = Math.max(largest, x);
        }
        return best;
    }
}
