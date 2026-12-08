import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Solution {
    public int findRotateSteps(String ring, String key) {
        int r = ring.length(), m = key.length();
        Map<Character, List<Integer>> copies = new HashMap<>();
        for (int i = 0; i < r; i++) {
            copies.computeIfAbsent(ring.charAt(i), c -> new ArrayList<>()).add(i);
        }
        // cost[p]: fewest steps to spell the rest of the word when dial position p is under the pointer.
        int[] cost = new int[r];
        for (int i = m - 1; i >= 0; i--) {
            int[] next = new int[r];
            for (int p = 0; p < r; p++) {
                int best = Integer.MAX_VALUE;
                for (int q : copies.get(key.charAt(i))) {
                    int d = Math.abs(p - q);
                    d = Math.min(d, r - d);
                    best = Math.min(best, d + 1 + cost[q]);
                }
                next[p] = best;
            }
            cost = next;
        }
        return cost[0];
    }
}
