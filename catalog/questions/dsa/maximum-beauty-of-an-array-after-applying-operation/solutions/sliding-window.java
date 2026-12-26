import java.util.Arrays;

class Solution {
    public int maximumBeauty(int[] nums, int k) {
        Arrays.sort(nums);
        int left = 0;
        int best = 0;
        int span = 2 * k;

        for (int right = 0; right < nums.length; right++) {
            while (nums[right] - nums[left] > span) {
                left++;
            }
            int size = right - left + 1;
            if (size > best) {
                best = size;
            }
        }

        return best;
    }
}
