import java.util.*;

class Solution {
    public boolean canReorderDoubled(int[] arr) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int x : arr) count.merge(x, 1, Integer::sum);
        List<Integer> values = new ArrayList<>(count.keySet());
        values.sort((a, b) -> Math.abs(a) - Math.abs(b));
        for (int value : values) {
            int here = count.getOrDefault(value, 0);
            if (here == 0) continue;
            int twice = count.getOrDefault(2 * value, 0);
            if (twice < here) return false;
            count.put(2 * value, twice - here);
            count.put(value, 0);
        }
        return true;
    }
}
