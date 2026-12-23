import java.util.ArrayList;
import java.util.List;

class Solution {
    public int knapsackMaxValue(int[] values, int[] weights, int capacity) {
        // Try every subset of items, and keep the most value among the subsets that fit.
        int n = values.length;
        int best = 0;
        for (long mask = 0; mask < (1L << n); mask++) {
            // Bit i of mask says whether item i is taken.
            List<Integer> taken = new ArrayList<>();
            int total_weight = 0;
            int total_value = 0;
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) {
                    taken.add(values[i]);
                    total_weight += weights[i];
                    total_value += values[i];
                }
            }
            if (total_weight <= capacity && total_value > best) {
                best = total_value;
            }
        }
        return best;
    }
}
