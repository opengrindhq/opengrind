import java.util.*;

class Solution {
    public long maximumTotalDamage(int[] power) {
        TreeMap<Integer, Long> groupTotal = new TreeMap<>();
        for (int p : power) groupTotal.merge(p, (long) p, Long::sum);
        List<Integer> values = new ArrayList<>(groupTotal.keySet());
        int d = values.size();
        long[] best = new long[d];  // best[i]: best total using only the damages up to values[i]
        for (int i = 0; i < d; i++) {
            int v = values.get(i);
            int limit = v - 3;  // an earlier damage up to here fits with v
            long earlier = 0;
            for (int j = 0; j < i; j++) {
                if (values.get(j) <= limit) earlier = Math.max(earlier, best[j]);
            }
            long group = groupTotal.get(v);
            long cast = earlier + group;
            long skip = i > 0 ? best[i - 1] : 0;
            best[i] = Math.max(skip, cast);
        }
        return best[d - 1];
    }
}
