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
        List<Integer> ranked = new ArrayList<>(counts.keySet());
        ranked.sort((a, b) -> counts.get(b) - counts.get(a));
        int[] result = new int[k];
        for (int i = 0; i < k; i++) result[i] = ranked.get(i);
        return result;
    }
}
