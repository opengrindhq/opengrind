import java.util.HashMap;
import java.util.Map;

class Solution {
    public int subarraySum(int[] nums, int k) {
        // seen.get(t) is how many times the running total t has come up; the empty start counts once.
        Map<Integer, Integer> seen = new HashMap<>();
        seen.put(0, 1);
        int total = 0, count = 0;
        for (int x : nums) {
            total += x;
            int need = total - k;  // the total just before a piece that ends here and sums to k
            int found = seen.getOrDefault(need, 0);
            count += found;
            seen.merge(total, 1, Integer::sum);
        }
        return count;
    }
}
