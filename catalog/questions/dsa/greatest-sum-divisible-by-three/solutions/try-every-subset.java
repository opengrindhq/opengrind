import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxSumDivThree(int[] nums) {
        // Try every subset, and keep the largest sum that divides by three.
        int n = nums.length;
        int best = 0;
        for (long mask = 0; mask < (1L << n); mask++) {
            // Bit i of mask says whether nums[i] is taken.
            List<Integer> taken = new ArrayList<>();
            int total = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    taken.add(nums[i]);
                    total += nums[i];
                }
            }
            int left = total % 3;
            if (left == 0 && total > best) best = total;
        }
        return best;
    }
}
