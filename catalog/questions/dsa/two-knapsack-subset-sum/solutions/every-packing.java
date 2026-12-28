import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxPackedWeight(int[] arr, int w1, int w2) {
        // Each entry is one packing: weight in the first knapsack, weight in the second.
        List<int[]> packings = new ArrayList<>();
        packings.add(new int[] {0, 0});
        int best = 0;
        for (int x : arr) {
            // Leaving x out keeps every packing on the list. Packing x adds new ones at the end.
            int count = packings.size();
            for (int i = 0; i < count; i++) {
                int a = packings.get(i)[0];
                int b = packings.get(i)[1];
                if (a + x <= w1) {
                    packings.add(new int[] {a + x, b});
                    best = Math.max(best, a + b + x);
                }
                if (b + x <= w2) {
                    packings.add(new int[] {a, b + x});
                    best = Math.max(best, a + b + x);
                }
            }
        }
        return best;
    }
}
