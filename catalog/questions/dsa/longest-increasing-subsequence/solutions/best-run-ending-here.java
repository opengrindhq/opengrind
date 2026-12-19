import java.util.Arrays;

class Solution {
    public int lengthOfLis(int[] nums) {
        // best[i] is the longest rising run that ends at nums[i]. Alone, a value is a run of 1.
        int[] best = new int[nums.length];
        Arrays.fill(best, 1);
        for (int i = 0; i < nums.length; i++) {
            for (int j = 0; j < i; j++) {
                // Only an earlier, strictly smaller value can come just before nums[i].
                if (nums[j] < nums[i]) {
                    best[i] = Math.max(best[i], best[j] + 1);
                }
            }
        }
        return Arrays.stream(best).max().getAsInt();
    }
}
