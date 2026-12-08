import java.util.*;

class Solution {
    public int maximumUniqueSubarray(int[] nums) {
        Set<Integer> inside = new HashSet<>();
        int left = 0;
        int total = 0;
        int best = 0;
        for (int x : nums) {
            while (inside.contains(x)) {
                inside.remove(nums[left]);
                total -= nums[left];
                left++;
            }
            inside.add(x);
            total += x;
            best = Math.max(best, total);
        }
        return best;
    }
}
