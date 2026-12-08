import java.util.Arrays;

class Solution {
    public long largestPerimeter(int[] nums) {
        Arrays.sort(nums);
        long runningSum = 0;
        long ans = -1;
        for (int x : nums) {
            if (runningSum > x) {
                ans = runningSum + x;
            }
            runningSum += x;
        }
        return ans;
    }
}
