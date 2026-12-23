import java.util.HashMap;
import java.util.Map;

class Solution {
    public int[] singleNumber(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : nums) {
            int copies = counts.getOrDefault(value, 0) + 1;
            counts.put(value, copies);
        }
        int[] out = new int[2];
        int found = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey();
            int count = entry.getValue();
            if (count == 1) {
                out[found++] = value;
            }
        }
        return out;
    }
}
