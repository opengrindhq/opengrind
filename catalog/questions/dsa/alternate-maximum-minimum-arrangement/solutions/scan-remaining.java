import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] rearrangeAlternate(int[] arr) {
        List<Integer> pool = new ArrayList<>();  // the values not placed yet
        for (int value : arr) pool.add(value);
        int[] out = new int[arr.length];
        int k = 0;
        boolean takeMax = true;
        while (!pool.isEmpty()) {
            int pick = 0;
            for (int i = 1; i < pool.size(); i++) {
                boolean better = takeMax ? pool.get(i) > pool.get(pick) : pool.get(i) < pool.get(pick);
                if (better) pick = i;
            }
            int value = pool.remove(pick);
            out[k++] = value;
            takeMax = !takeMax;
        }
        return out;
    }
}
