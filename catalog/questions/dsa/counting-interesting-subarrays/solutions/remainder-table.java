import java.util.HashMap;
import java.util.Map;

class Solution {
    public long countInterestingSubarrays(int[] nums, int modulo, int k) {
        Map<Integer, Integer> seen = new HashMap<>();  // how many times each running count has come up
        seen.put(0, 1);                                // the empty start counts once
        int count = 0;                                 // marked positions so far, kept mod modulo
        long answer = 0;
        for (int x : nums) {
            int mark = x % modulo == k ? 1 : 0;
            count = (count + mark) % modulo;
            // The count just before a part that ends here and passes. Adding modulo keeps it from going negative.
            int need = (count - k + modulo) % modulo;
            int found = seen.getOrDefault(need, 0);
            answer += found;
            seen.merge(count, 1, Integer::sum);
        }
        return answer;
    }
}
