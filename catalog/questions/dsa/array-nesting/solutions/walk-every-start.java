import java.util.HashSet;
import java.util.Set;

class Solution {
    public int arrayNesting(int[] nums) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            Set<Integer> seen = new HashSet<>();
            int x = start;
            while (!seen.contains(x)) {
                seen.add(x);
                x = nums[x];
            }
            best = Math.max(best, seen.size());
        }
        return best;
    }
}
