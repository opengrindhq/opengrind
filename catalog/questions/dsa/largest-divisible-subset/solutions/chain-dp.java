import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;

class Solution {
    public int[] largestDivisibleSubset(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        // size[i] is how many values the largest set ending at values[i] holds.
        // prev[i] is the position of the value just before it in that set, or -1.
        int[] size = new int[n];
        int[] prev = new int[n];
        int best = 0, bestSize = 0;
        for (int i = 0; i < n; i++) {
            // Only a smaller value can divide values[i]. Find the one whose set is largest.
            int before = -1, beforeSize = 0;
            for (int j = 0; j < i; j++) {
                if (values[i] % values[j] == 0) {
                    if (size[j] > beforeSize) {
                        before = j;
                        beforeSize = size[j];
                    }
                }
            }
            size[i] = beforeSize + 1;
            prev[i] = before;
            if (size[i] > bestSize) {
                best = i;
                bestSize = size[i];
            }
        }
        // Walk back from the end of the largest set.
        List<Integer> chain = new ArrayList<>();
        for (int at = best; at != -1; at = prev[at]) {
            chain.add(values[at]);
        }
        Collections.reverse(chain);
        return chain.stream().mapToInt(Integer::intValue).toArray();
    }
}
