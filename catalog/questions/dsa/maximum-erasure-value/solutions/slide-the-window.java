import java.util.*;

class Solution {
    public int maximumUniqueSubarray(int[] nums) {
        Set<Integer> inside = new HashSet<>();
        int left = 0;
        int total = 0;
        int best = 0;
        for (int right = 0; right < nums.length; right++) {
            int x = nums[right];
            // Drop values from the front until the old copy of x is gone.
            while (inside.contains(x)) {
                int gone = nums[left];
                inside.remove(gone);
                total -= gone;
                left++;
            }
            inside.add(x);
            total += x;
            best = Math.max(best, total);
        }
        return best;
    }
}
