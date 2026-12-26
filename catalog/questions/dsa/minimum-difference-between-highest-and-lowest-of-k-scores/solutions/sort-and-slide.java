import java.util.Arrays;

class Solution {
    public int minimumDifference(int[] nums, int k) {
        if (k <= 1) return 0;
        Arrays.sort(nums);
        int best = nums[k - 1] - nums[0];
        for (int i = 1; i + k - 1 < nums.length; i++) {
            int end = i + k - 1;
            int spread = nums[end] - nums[i];
            if (spread < best) {
                best = spread;
            }
        }
        return best;
    }
}
