import java.util.HashMap;
import java.util.Map;

class Solution {
    public int fewestInsertions(int[] target, int[] arr) {
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < target.length; i++) {
            position.put(target[i], i);
        }
        int[] tails = new int[target.length];
        int size = 0;
        for (int value : arr) {
            Integer p = position.get(value);
            if (p == null) continue;
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (tails[mid] < p) lo = mid + 1;
                else hi = mid;
            }
            tails[lo] = p;
            if (lo == size) size++;
        }
        return target.length - size;
    }
}
