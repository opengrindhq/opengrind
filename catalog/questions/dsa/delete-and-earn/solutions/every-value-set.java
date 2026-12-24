import java.util.*;

class Solution {
    public int deleteAndEarn(int[] nums) {
        TreeMap<Integer, Integer> worth = new TreeMap<>();  // all copies of a kept value earn
        for (int x : nums) worth.merge(x, x, Integer::sum);
        List<Integer> values = new ArrayList<>(worth.keySet());
        int best = 0;
        for (long mask = 0; mask < (1L << values.size()); mask++) {
            List<Integer> chosen = new ArrayList<>();
            for (int i = 0; i < values.size(); i++) {
                if (((mask >> i) & 1) == 1) chosen.add(values.get(i));
            }
            int total = 0;
            for (int v : chosen) total += worth.get(v);
            // Two chosen values one apart would delete each other.
            boolean clash = false;
            for (int i = 1; i < chosen.size(); i++) {
                if (chosen.get(i) - chosen.get(i - 1) == 1) clash = true;
            }
            if (clash) continue;
            best = Math.max(best, total);
        }
        return best;
    }
}
