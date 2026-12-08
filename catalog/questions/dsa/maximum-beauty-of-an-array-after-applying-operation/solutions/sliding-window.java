import java.util.Arrays;

class Solution {
    public int maximumBeauty(int[] nums, int k) {
        Arrays.sort(nums);
        int left = 0;
        int maxBeauty = 0;
        int maxDiff = 2 * k;

        for (int right = 0; right < nums.length; right++) {
            while (nums[right] - nums[left] > maxDiff) {
                left++;
            }
            int windowSize = right - left + 1;
            if (windowSize > maxBeauty) {
                maxBeauty = windowSize;
            }
        }

        return maxBeauty;
    }
}
