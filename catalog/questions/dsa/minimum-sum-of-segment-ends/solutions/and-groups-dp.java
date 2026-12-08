import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

class Solution {
    public int minSegmentEndSum(int[] nums, int[] targets) {
        final long INF = Long.MAX_VALUE / 4;
        int n = nums.length;
        long[] before = new long[n + 1];
        Arrays.fill(before, INF);
        before[0] = 0;
        for (int t : targets) {
            long[] after = new long[n + 1];
            Arrays.fill(after, INF);
            Map<Integer, Long> leastByAnd = new HashMap<>();
            for (int i = 0; i < n; i++) {
                int x = nums[i];
                Map<Integer, Long> extended = new HashMap<>();
                for (Map.Entry<Integer, Long> entry : leastByAnd.entrySet()) {
                    extended.merge(entry.getKey() & x, entry.getValue(), (a, b) -> Math.min(a, b));
                }
                if (before[i] < INF) {
                    extended.merge(x, before[i], (a, b) -> Math.min(a, b));
                }
                leastByAnd = extended;
                Long found = leastByAnd.get(t);
                if (found != null) after[i + 1] = found + x;
            }
            before = after;
        }
        return before[n] < INF ? (int) before[n] : -1;
    }
}
