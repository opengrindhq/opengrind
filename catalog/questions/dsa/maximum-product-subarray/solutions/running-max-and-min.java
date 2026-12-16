class Solution {
    public int maxProduct(int[] nums) {
        long largest = nums[0], smallest = nums[0], best = nums[0];
        for (int i = 1; i < nums.length; i++) {
            long x = nums[i];
            // A run ending here is x alone, or a run that ended just before, times x.
            long fromLargest = largest * x;
            long fromSmallest = smallest * x;
            // A negative x turns the smallest product into the largest, so both are kept.
            largest = Math.max(x, Math.max(fromLargest, fromSmallest));
            smallest = Math.min(x, Math.min(fromLargest, fromSmallest));
            best = Math.max(best, largest);
        }
        return (int) best;
    }
}
