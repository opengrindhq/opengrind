import java.util.ArrayList;
import java.util.List;

class Solution {
    public int shipWithinDays(int[] weights, int days) {
        // The heaviest package ships whole, so no smaller capacity can work.
        int heaviest = 0;
        for (int w : weights) {
            heaviest = Math.max(heaviest, w);
        }
        for (int capacity = heaviest;; capacity++) {
            // Load greedily: a package starts a new day only when it would push the open day over the capacity.
            List<List<Integer>> loads = new ArrayList<>();
            loads.add(new ArrayList<>());
            int load = 0;
            for (int w : weights) {
                int grown = load + w;
                if (grown > capacity) {
                    loads.add(new ArrayList<>());
                    load = w;
                } else {
                    load = grown;
                }
                loads.get(loads.size() - 1).add(w);
            }
            int needed = loads.size();
            if (needed <= days) {
                return capacity;
            }
        }
    }
}
