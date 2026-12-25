import java.util.*;

class Solution {
    public int maximumUniqueSubarray(int[] nums) {
        int best = 0;
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            Set<Integer> seen = new HashSet<>();
            int total = 0;
            for (int end = start; end < n; end++) {
                if (seen.contains(nums[end])) {
                    break;  // every longer run from this start holds both copies too
                }
                seen.add(nums[end]);
                total += nums[end];
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
