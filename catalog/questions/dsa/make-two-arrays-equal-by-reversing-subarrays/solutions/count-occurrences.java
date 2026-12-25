import java.util.HashMap;
import java.util.Map;

class Solution {
    public boolean canBeEqual(int[] target, int[] arr) {
        Map<Integer, Integer> balance = new HashMap<>();
        for (int value : target) {
            int count = balance.getOrDefault(value, 0) + 1;
            balance.put(value, count);
        }
        for (int value : arr) {
            int count = balance.getOrDefault(value, 0) - 1;
            balance.put(value, count);
        }
        for (int count : balance.values()) {
            if (count != 0) return false;
        }
        return true;
    }
}
