import java.util.HashSet;
import java.util.Set;

class Solution {
    public boolean hasZeroSumSubarray(int[] nums) {
        Set<Long> seen = new HashSet<>();
        seen.add(0L);  // the total before any number
        long total = 0;
        for (int x : nums) {
            total += x;
            if (seen.contains(total)) return true;  // the numbers since then add up to 0
            seen.add(total);
        }
        return false;
    }
}
