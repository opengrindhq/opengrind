import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Solution {
    public int[] topKFrequent(int[] nums, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : nums) {
            int count = counts.getOrDefault(value, 0) + 1;
            counts.put(value, count);
        }
        List<List<Integer>> buckets = new ArrayList<>();
        for (int i = 0; i <= nums.length; i++) buckets.add(new ArrayList<>());
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey(), count = entry.getValue();
            buckets.get(count).add(value);
        }
        int[] result = new int[k];
        int found = 0;
        for (int count = nums.length; count >= 1 && found < k; count--) {
            for (int value : buckets.get(count)) {
                if (found < k) result[found++] = value;
            }
        }
        return result;
    }
}
