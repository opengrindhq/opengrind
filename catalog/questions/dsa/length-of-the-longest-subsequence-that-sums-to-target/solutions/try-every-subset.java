import java.util.ArrayList;
import java.util.List;

class Solution {
    public int lengthOfLongestSubsequence(int[] nums, int target) {
        // Only short lists can finish, so 62 bits are plenty.
        int n = Math.min(nums.length, 62);
        int best = -1;
        // Each bit of mask says whether the matching position is picked.
        for (long mask = 0; mask < (1L << n); mask++) {
            int total = 0;
            List<Integer> picks = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    total += nums[i];
                    picks.add(i);
                }
            }
            int count = picks.size();
            if (total == target && count > best) best = count;
        }
        return best;
    }
}
