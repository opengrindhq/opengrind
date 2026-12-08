class Solution {
    public int maximizeSum(int[] nums, int k) {
        int largest = 0;
        for (int x : nums) {
            largest = Math.max(largest, x);
        }
        // Each round picks the current largest, which is the value put back the round before.
        return largest * k + k * (k - 1) / 2;
    }
}
