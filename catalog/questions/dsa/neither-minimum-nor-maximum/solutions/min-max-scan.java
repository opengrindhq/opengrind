class Solution {
    public int findNonMinOrMax(int[] nums) {
        int low = Integer.MAX_VALUE;
        int high = Integer.MIN_VALUE;
        for (int x : nums) {
            low = Math.min(low, x);
            high = Math.max(high, x);
        }
        // Strictly between the two extremes: neither the smallest nor the largest.
        for (int x : nums) {
            if (x > low && x < high) {
                return x;
            }
        }
        return -1;
    }
}
