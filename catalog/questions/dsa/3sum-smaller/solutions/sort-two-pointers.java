class Solution {
    public long countTriplets(int[] nums, int target) {
        Arrays.sort(nums);
        int n = nums.length;
        long total = 0;
        for (int i = 0; i + 2 < n; i++) {
            int left = i + 1, right = n - 1;
            while (left < right) {
                if (nums[i] + nums[left] + nums[right] < target) {
                    total += right - left;  // every right position from left + 1 to right also works
                    left++;
                } else {
                    right--;
                }
            }
        }
        return total;
    }
}
