import java.util.*;

class Solution {
    public boolean canReorderDoubled(int[] arr) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int x : arr) count.merge(x, 1, Integer::sum);
        List<Integer> values = new ArrayList<>(count.keySet());
        // Smallest size first: no value left is small enough to have this one as its double.
        values.sort((a, b) -> Math.abs(a) - Math.abs(b));
        for (int value : values) {
            int copies = count.getOrDefault(value, 0);
            if (copies == 0) continue;
            int twice = 2 * value;
            int doubles = count.getOrDefault(twice, 0);
            if (doubles < copies) return false;
            count.put(twice, doubles - copies);
            count.put(value, 0);
        }
        return true;
    }
}
