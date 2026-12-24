import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minCapability(int[] nums, int k) {
        int n = nums.length;
        int best = -1;
        for (long mask = 1; mask < (1L << n); mask++) {
            // Bit i of mask says whether house i is robbed.
            List<Integer> picked = new ArrayList<>();
            boolean touching = false;
            int capability = 0;
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) {
                    if (!picked.isEmpty() && picked.get(picked.size() - 1) == i - 1) {
                        touching = true;
                    }
                    picked.add(i);
                    capability = Math.max(capability, nums[i]);
                }
            }
            if (picked.size() < k || touching) {
                continue;
            }
            if (best == -1 || capability < best) {
                best = capability;
            }
        }
        return best;
    }
}
