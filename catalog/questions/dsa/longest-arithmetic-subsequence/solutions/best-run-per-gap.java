import java.util.HashMap;
import java.util.Map;

class Solution {
    public int longestArithSeqLength(int[] nums) {
        int n = nums.length;
        int best = 2;  // any two numbers form a run
        // runs.get(i) maps each step to the longest run that ends at position i with that step.
        Map<Integer, Map<Integer, Integer>> runs = new HashMap<>();
        for (int j = 0; j < n; j++) {
            Map<Integer, Integer> here = new HashMap<>();
            for (int i = 0; i < j; i++) {
                int step = nums[j] - nums[i];
                int length = runs.get(i).getOrDefault(step, 1) + 1;
                here.merge(step, length, Math::max);
            }
            runs.put(j, here);
            for (int v : here.values()) {
                best = Math.max(best, v);
            }
        }
        return best;
    }
}
