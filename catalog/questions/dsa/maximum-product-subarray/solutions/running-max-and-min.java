class Solution {
    public int maxProduct(int[] nums) {
        long largest = nums[0], smallest = nums[0], best = nums[0];
        for (int i = 1; i < nums.length; i++) {
            long x = nums[i];
            long a = x, b = largest * x, c = smallest * x;
            // A negative value swaps the roles of the largest and smallest running products.
            largest = Math.max(a, Math.max(b, c));
            smallest = Math.min(a, Math.min(b, c));
            best = Math.max(best, largest);
        }
        return (int) best;
    }
}
