import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Solution {
    public int numberOfArithmeticSlices(int[] nums) {
        int n = nums.length;
        // ways.get(i) maps each step to how many runs of two or more values end at position i with that step.
        List<Map<Long, Long>> ways = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            ways.add(new HashMap<>());
        }
        long total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                long step = (long) nums[i] - nums[j];  // can need more than 32 bits
                long extend = ways.get(j).getOrDefault(step, 0L);  // runs ending at j that nums[i] can join
                total += extend;  // each now has three or more values
                long kept = ways.get(i).getOrDefault(step, 0L);  // an equal value earlier may have given this step
                long count = kept + extend + 1;  // the 1 is the pair (j, i), a new run of two
                ways.get(i).put(step, count);
            }
        }
        return (int) total;
    }
}
