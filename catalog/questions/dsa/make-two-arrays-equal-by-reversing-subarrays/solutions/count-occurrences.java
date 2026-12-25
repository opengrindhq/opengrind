import java.util.HashMap;
import java.util.Map;

class Solution {
    public boolean canBeEqual(int[] target, int[] arr) {
        Map<Integer, Integer> balance = new HashMap<>();
        for (int value : target) balance.merge(value, 1, Integer::sum);
        for (int value : arr) balance.merge(value, -1, Integer::sum);
        for (int count : balance.values()) {
            if (count != 0) return false;
        }
        return true;
    }
}
