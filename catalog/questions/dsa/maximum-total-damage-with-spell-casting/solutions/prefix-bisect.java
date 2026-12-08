class Solution {
    public long maximumTotalDamage(int[] power) {
        TreeMap<Integer, Long> weight = new TreeMap<>();
        for (int p : power) weight.merge(p, (long) p, Long::sum);
        int d = weight.size();
        long[] values = new long[d];
        long[] totals = new long[d];
        int i = 0;
        for (Map.Entry<Integer, Long> e : weight.entrySet()) {
            values[i] = e.getKey();
            totals[i] = e.getValue();
            i++;
        }
        // best[i]: best total using only the first i distinct damages.
        long[] best = new long[d + 1];
        for (int idx = 0; idx < d; idx++) {
            // Binary search: the first earlier position whose damage is above values[idx] - 3.
            int lo = 0, hi = idx;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (values[mid] <= values[idx] - 3) lo = mid + 1;
                else hi = mid;
            }
            best[idx + 1] = Math.max(best[idx], best[lo] + totals[idx]);
        }
        return best[d];
    }
}
