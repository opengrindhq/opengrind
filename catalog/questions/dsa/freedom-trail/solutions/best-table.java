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
            char letter = key.charAt(i);
            int[] row = new int[r];
            for (int p = 0; p < r; p++) {
                int best = Integer.MAX_VALUE;
                int land = -1;
                for (int q : copies.get(letter)) {
                    int gap = Math.abs(p - q);
                    int turns = Math.min(gap, r - gap); // the shorter way round
                    int after = cost[q];
                    int total = turns + 1 + after;
                    if (total < best) {
                        best = total;
                        land = q; // the copy this cost lands on
                    }
                }
                row[p] = best;
            }
            cost = row;
        }
        return cost[0];
    }
}
