class Solution {
    public int maxSubarrayLength(int[] nums, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        int left = 0, best = 0;
        for (int right = 0; right < nums.length; right++) {
            counts.merge(nums[right], 1, Integer::sum);
            // Only the value just added can be over k, so drop from the left until it is back to k.
            while (counts.get(nums[right]) > k) {
                counts.merge(nums[left], -1, Integer::sum);
                left++;
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
