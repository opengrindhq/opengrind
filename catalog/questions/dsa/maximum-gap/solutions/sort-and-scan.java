import java.util.Arrays;

class Solution {
    public int maximumGap(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int best = 0;
        for (int i = 1; i < ordered.length; i++) {
            int left = ordered[i - 1];
            int right = ordered[i];
            int gap = right - left;
            best = Math.max(best, gap);
        }
        return best;
    }
}
