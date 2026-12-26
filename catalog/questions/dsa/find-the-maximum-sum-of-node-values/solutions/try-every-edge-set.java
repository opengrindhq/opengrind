import java.util.ArrayList;
import java.util.List;

class Solution {
    public long maximumValueSum(int[] nums, int k, int[][] edges) {
        long best = 0;
        for (long chosen = 0; chosen < (1L << edges.length); chosen++) {
            // Bit i of chosen says whether edge i is used.
            List<int[]> used = new ArrayList<>();
            for (int i = 0; i < edges.length; i++) {
                if ((chosen >> i & 1) == 1) used.add(edges[i]);
            }
            int[] values = nums.clone();
            for (int[] edge : used) {
                values[edge[0]] ^= k;
                values[edge[1]] ^= k;
            }
            long total = 0;
            for (int value : values) total += value;
            best = Math.max(best, total);
        }
        return best;
    }
}
