class Solution {
    public long maximumTripletValue(int[] nums) {
        long best = 0;
        long bestDiff = 0;  // largest nums[i] - nums[j] over the pairs seen so far
        long largest = 0;   // largest number seen so far
        for (int x : nums) {
            long value = bestDiff * x;       // x as the third number
            best = Math.max(best, value);
            long diff = largest - x;         // x as the second number
            bestDiff = Math.max(bestDiff, diff);
            largest = Math.max(largest, x);  // x as the first number, for later
        }
        return best;
    }
}
