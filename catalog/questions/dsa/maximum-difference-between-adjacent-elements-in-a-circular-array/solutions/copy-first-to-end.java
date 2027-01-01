import java.util.Arrays;

class Solution {
    public int maxAdjacentDistance(int[] nums) {
        int n = nums.length;
        int[] line = Arrays.copyOf(nums, n + 1);
        line[n] = nums[0]; // the first number again, so the last one has a next
        int best = 0;
        for (int i = 0; i < n; i++) {
            int gap = Math.abs(line[i] - line[i + 1]);
            best = Math.max(best, gap);
        }
        return best;
    }
}
