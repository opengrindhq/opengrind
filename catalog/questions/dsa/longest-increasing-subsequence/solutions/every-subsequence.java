import java.util.ArrayList;
import java.util.List;

class Solution {
    public int lengthOfLis(int[] nums) {
        int n = nums.length;
        int best = 0;
        // Each bit of mask says whether that value is kept.
        for (long mask = 1; mask < (1L << n); mask++) {
            List<Integer> picked = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) {
                    picked.add(nums[i]);
                }
            }
            boolean rising = true;
            for (int k = 1; k < picked.size(); k++) {
                if (picked.get(k - 1) >= picked.get(k)) {
                    rising = false;
                    break;
                }
            }
            if (rising) {
                best = Math.max(best, picked.size());
            }
        }
        return best;
    }
}
