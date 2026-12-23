class Solution {
    public List<Integer> maxSlidingWindow(int[] nums, int k) {
        List<Integer> result = new ArrayList<>();
        for (int start = 0; start + k <= nums.length; start++) {
            int end = start + k - 1;
            int best = start; // position of the largest number seen in this window
            for (int i = start + 1; i <= end; i++) {
                if (nums[i] > nums[best]) best = i;
            }
            result.add(nums[best]);
        }
        return result;
    }
}
