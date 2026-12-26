import java.util.Arrays;

class Solution {
    public long largestPerimeter(int[] nums) {
        Arrays.sort(nums);
        long runningSum = 0;
        long best = -1;
        for (int x : nums) {
            if (runningSum > x) {
                best = runningSum + x;
            }
            runningSum += x;
        }
        return best;
    }
}
