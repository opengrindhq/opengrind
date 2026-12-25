import java.util.HashMap;

class Solution {
    public long maximumSubarraySum(int[] nums, int k) {
        HashMap<Long, Long> lowest = new HashMap<>();  // each value a run can start with, and the lowest running total just before such a start
        long prefix = 0, best = 0;
        boolean found = false;
        for (int x : nums) {
            long[] partners = {(long) x - k, (long) x + k};
            for (long partner : partners) {
                Long before = lowest.get(partner);
                if (before != null) {
                    long total = prefix + x - before;  // the sum of the run from that start to here
                    if (!found || total > best) {
                        best = total;
                        found = true;
                    }
                }
            }
            Long current = lowest.get((long) x);
            if (current == null || prefix < current) lowest.put((long) x, prefix);
            prefix += x;
        }
        return found ? best : 0;
    }
}
