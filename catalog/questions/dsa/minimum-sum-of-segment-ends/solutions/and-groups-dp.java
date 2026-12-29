import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Solution {
    public int minSegmentEndSum(int[] nums, int[] targets) {
        final long INF = Long.MAX_VALUE / 4;
        int n = nums.length;
        // before[i]: least total for the first i numbers, cut into the pieces handled so far
        long[] before = new long[n + 1];
        Arrays.fill(before, INF);
        before[0] = 0;
        for (int t : targets) {
            long[] after = new long[n + 1];
            Arrays.fill(after, INF);
            // for each AND value of nums[start..end], the least `before` over the starts that give it
            Map<Integer, Long> leastByAnd = new HashMap<>();
            for (int end = 0; end < n; end++) {
                int x = nums[end];
                // every stored group takes in x, and a new piece may start at x
                List<long[]> offers = new ArrayList<>();
                for (Map.Entry<Integer, Long> entry : leastByAnd.entrySet()) {
                    offers.add(new long[] {entry.getKey() & x, entry.getValue()});
                }
                if (before[end] < INF) offers.add(new long[] {x, before[end]});
                leastByAnd = new HashMap<>();
                for (long[] offer : offers) leastByAnd.merge((int) offer[0], offer[1], Math::min);
                // this piece ends at nums[end], and its value is that last number
                if (leastByAnd.containsKey(t)) {
                    long cheapest = leastByAnd.get(t);
                    long total = cheapest + x;
                    after[end + 1] = total;
                }
            }
            before = after;
        }
        return before[n] < INF ? (int) before[n] : -1;
    }
}
