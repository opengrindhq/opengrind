import java.util.*;

class Solution {
    public int minCost(String colors, int[] neededTime) {
        int n = colors.length();
        int best = -1; // -1 until a set fits
        // Each bit of mask says whether that balloon is taken off.
        for (long mask = 0; mask < (1L << n); mask++) {
            List<Integer> taken = new ArrayList<>();
            List<Character> kept = new ArrayList<>();
            int cost = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    taken.add(i);
                    cost += neededTime[i];
                } else {
                    kept.add(colors.charAt(i));
                }
            }
            boolean fits = true;
            for (int k = 0; k + 1 < kept.size(); k++) {
                if (kept.get(k).equals(kept.get(k + 1))) fits = false;
            }
            if (fits && (best == -1 || cost < best)) best = cost;
        }
        return best;
    }
}
