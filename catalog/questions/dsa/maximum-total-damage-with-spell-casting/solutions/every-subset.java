import java.util.*;

class Solution {
    public long maximumTotalDamage(int[] power) {
        TreeMap<Integer, Long> groupTotal = new TreeMap<>();  // equal damages never clash, so they are cast together
        for (int p : power) groupTotal.merge(p, (long) p, Long::sum);
        List<Integer> values = new ArrayList<>(groupTotal.keySet());
        int d = values.size();
        long best = 0;
        boolean[] cast = new boolean[d];  // the set being tried: which damages it casts
        while (true) {
            List<Integer> chosen = new ArrayList<>();
            for (int i = 0; i < d; i++) {
                if (cast[i]) chosen.add(values.get(i));
            }
            long total = 0;
            for (int v : chosen) total += groupTotal.get(v);
            // Two chosen damages one or two apart clash.
            boolean clash = false;
            for (int i = 1; i < chosen.size(); i++) {
                if (chosen.get(i) - chosen.get(i - 1) < 3) clash = true;
            }
            if (!clash) best = Math.max(best, total);
            // Move to the next set, the way a binary number counts up by one.
            int next = 0;
            while (next < d && cast[next]) cast[next++] = false;
            if (next == d) return best;
            cast[next] = true;
        }
    }
}
