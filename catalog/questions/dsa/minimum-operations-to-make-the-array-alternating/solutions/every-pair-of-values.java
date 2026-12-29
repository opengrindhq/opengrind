import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Solution {
    public int minimumOperations(int[] nums) {
        List<List<int[]>> groups = new ArrayList<>();
        for (int p = 0; p < 2; p++) {
            Map<Integer, Integer> counts = new HashMap<>();
            int size = 0;
            for (int i = p; i < nums.length; i += 2) {
                counts.merge(nums[i], 1, Integer::sum);
                size++;
            }
            // Each option: the value, how many the group holds, changes to make the whole group that value.
            List<int[]> options = new ArrayList<>();
            for (Map.Entry<Integer, Integer> e : counts.entrySet()) {
                options.add(new int[] {e.getKey(), e.getValue(), size - e.getValue()});
            }
            if (options.size() < 2) options.add(new int[] {-1, 0, size});  // a new value: -1 is never in the array
            groups.add(options);
        }
        int result = nums.length;
        for (int[] even : groups.get(0)) {
            for (int[] odd : groups.get(1)) {
                int changes = even[2] + odd[2];
                if (even[0] != odd[0]) result = Math.min(result, changes);
            }
        }
        return result;
    }
}
