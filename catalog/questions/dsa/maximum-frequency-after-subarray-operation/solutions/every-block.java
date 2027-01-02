import java.util.Set;
import java.util.TreeSet;

class Solution {
    public int maxFrequency(int[] nums, int k) {
        int total = 0;
        for (int a : nums) {
            if (a == k) total++;
        }
        int best = total;
        Set<Integer> values = new TreeSet<>();  // the values worth turning into k
        for (int a : nums) {
            if (a != k) values.add(a);
        }
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            int[] counts = new int[101];
            int startBest = 0;  // the most copies of k any block from this start leaves
            for (int end = start; end < n; end++) {
                counts[nums[end]]++;
                for (int v : values) {
                    startBest = Math.max(startBest, total - counts[k] + counts[v]);
                }
            }
            best = Math.max(best, startBest);
        }
        return best;
    }
}
