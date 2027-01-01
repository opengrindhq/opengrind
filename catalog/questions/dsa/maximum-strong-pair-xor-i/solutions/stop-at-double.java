import java.util.Arrays;

class Solution {
    public int maximumStrongPairXor(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int best = 0;
        for (int i = 0; i < ordered.length - 1; i++) {
            int x = ordered[i];
            int limit = 2 * x;
            for (int j = i + 1; j < ordered.length; j++) {
                int y = ordered[j];
                if (y > limit) {
                    break;
                }
                int value = x ^ y;
                best = Math.max(best, value);
            }
        }
        return best;
    }
}
