import java.util.Arrays;

class Solution {
    public int jump(int[] nums) {
        int n = nums.length;
        // n stands for "not reached yet": no real count of jumps is that large.
        int[] fewest = new int[n];
        Arrays.fill(fewest, n);
        fewest[0] = 0;
        for (int j = 1; j < n; j++) {
            for (int i = 0; i < j; i++) {
                int far = i + nums[i];  // where the longest jump from cell i lands
                if (far >= j) {
                    int count = fewest[i] + 1;
                    fewest[j] = Math.min(fewest[j], count);
                }
            }
        }
        return fewest[n - 1];
    }
}
