import java.util.HashSet;
import java.util.Set;

class Solution {
    public int subarraysWithKDistinct(int[] nums, int k) {
        int total = 0;
        for (int start = 0; start < nums.length; start++) {
            Set<Integer> seen = new HashSet<>();
            int found = 0;  // subarrays from this start with exactly k different values
            for (int end = start; end < nums.length; end++) {
                seen.add(nums[end]);
                if (seen.size() > k) break;  // every longer one holds these values too
                if (seen.size() == k) found++;
            }
            total += found;
        }
        return total;
    }
}
