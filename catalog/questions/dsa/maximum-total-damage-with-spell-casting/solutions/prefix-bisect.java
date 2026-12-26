import java.util.*;

class Solution {
    public long maximumTotalDamage(int[] power) {
        TreeMap<Integer, Long> groupTotal = new TreeMap<>();
        for (int p : power) groupTotal.merge(p, (long) p, Long::sum);
        List<Integer> values = new ArrayList<>(groupTotal.keySet());
        int d = values.size();
        long[] best = new long[d + 1];  // best[i]: best total using only the first i different damages
        for (int i = 1; i <= d; i++) {
            int v = values.get(i - 1);
            int limit = v - 3;  // an earlier damage up to here fits with v
            // Binary search: j ends as how many earlier damages fit.
            int j = 0, hi = i - 1;
            while (j < hi) {
                int mid = (j + hi) / 2;
                if (values.get(mid) <= limit) j = mid + 1;
                else hi = mid;
            }
            long group = groupTotal.get(v);
            long cast = best[j] + group;
            long skip = best[i - 1];
            best[i] = Math.max(skip, cast);
        }
        return best[d];
    }
}
