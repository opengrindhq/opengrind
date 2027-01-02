import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxItemsUnderBudget(int[] costs, int[] types, int budget, int fee) {
        // Try every set of items, and keep the largest count among the sets the budget covers.
        int n = costs.length;
        int best = 0;
        for (long mask = 0; mask < (1L << n); mask++) {
            // Bit i of mask says whether item i is taken.
            List<Integer> taken = new ArrayList<>();
            long total = 0;
            long charge = 0;
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) {
                    taken.add(costs[i]);
                    total += costs[i];
                    if (types[i] == 1) charge = fee; // paid once, however many type-1 items are taken
                }
            }
            long paid = total + charge;
            if (paid <= budget && taken.size() > best) {
                best = taken.size();
            }
        }
        return best;
    }
}
