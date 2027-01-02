import java.util.ArrayList;
import java.util.List;

class Solution {
    public int findMinFibonacciNumbers(int k) {
        long[] fibs = new long[60];
        fibs[0] = 1;
        fibs[1] = 2;
        int len = 2;
        while (fibs[len - 1] <= k) {
            fibs[len] = fibs[len - 1] + fibs[len - 2];
            len++;
        }
        // fewest.get(amount) is the answer for that amount. Nothing is needed to make 0.
        List<Integer> fewest = new ArrayList<>();
        fewest.add(0);
        for (int amount = 1; amount <= k; amount++) {
            // 1 always fits, so there is always an earlier amount to build on.
            int smallest = fewest.get(amount - 1);
            for (long last : fibs) {
                // fibs holds a number above k before its unused places, so this always stops in time.
                if (last > amount) break;
                smallest = Math.min(smallest, fewest.get(amount - (int) last));
            }
            int here = smallest + 1;
            fewest.add(here);
        }
        return fewest.get(k);
    }
}
