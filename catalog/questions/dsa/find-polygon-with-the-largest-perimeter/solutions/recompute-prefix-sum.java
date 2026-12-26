import java.util.Arrays;

class Solution {
    public long largestPerimeter(int[] nums) {
        Arrays.sort(nums);
        long best = -1;
        for (int i = 2; i < nums.length; i++) {
            long shorterSum = 0;
            for (int j = 0; j < i; j++) {
                shorterSum += nums[j];
            }
            if (shorterSum > nums[i]) {
                best = shorterSum + nums[i];
            }
        }
        return best;
    }
}
