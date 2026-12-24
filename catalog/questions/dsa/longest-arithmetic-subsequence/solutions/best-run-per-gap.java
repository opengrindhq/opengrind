import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Solution {
    public int longestArithSeqLength(int[] nums) {
        int n = nums.length;
        int best = 2;  // any two numbers form a run
        // runs.get(i) maps each step to the longest run that ends at position i with that step.
        List<Map<Integer, Integer>> runs = new ArrayList<>();
        for (int j = 0; j < n; j++) {
            Map<Integer, Integer> here = new HashMap<>();
            runs.add(here);
            for (int i = 0; i < j; i++) {
                int step = nums[j] - nums[i];
                int before = runs.get(i).getOrDefault(step, 1);  // no run at i: nums[i] alone counts 1
                int length = before + 1;
                int kept = here.getOrDefault(step, 0);  // an equal number earlier may have given this step
                here.put(step, Math.max(kept, length));
                best = Math.max(best, here.get(step));
            }
        }
        return best;
    }
}
