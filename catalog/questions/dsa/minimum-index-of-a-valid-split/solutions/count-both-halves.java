import java.util.HashMap;
import java.util.Map;

class Solution {
    private static final int NONE = 0;  // every value is at least 1

    public int minimumIndex(int[] nums) {
        int n = nums.length;
        for (int i = 0; i < n - 1; i++) {
            int leftDominant = dominantOf(nums, 0, i + 1);
            int rightDominant = dominantOf(nums, i + 1, n);
            if (leftDominant != NONE && leftDominant == rightDominant) return i;
        }
        return -1;
    }

    // The dominant value of places start to end - 1.
    private int dominantOf(int[] nums, int start, int end) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int k = start; k < end; k++) counts.merge(nums[k], 1, Integer::sum);
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            if (2 * entry.getValue() > end - start) return entry.getKey();
        }
        return NONE;
    }
}
