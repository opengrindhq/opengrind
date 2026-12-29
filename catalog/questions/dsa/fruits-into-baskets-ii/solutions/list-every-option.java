import java.util.ArrayList;
import java.util.List;

class Solution {
    public int numOfUnplacedFruits(int[] fruits, int[] baskets) {
        boolean[] taken = new boolean[baskets.length];
        int unplaced = 0;
        for (int i = 0; i < fruits.length; i++) {
            int fruit = fruits[i];
            List<Integer> options = new ArrayList<>();
            for (int j = 0; j < baskets.length; j++) {
                int capacity = baskets[j];
                if (!taken[j] && capacity >= fruit) options.add(j);
            }
            if (!options.isEmpty()) {
                int chosen = options.get(0);
                taken[chosen] = true;
            } else {
                unplaced++;
            }
        }
        return unplaced;
    }
}
