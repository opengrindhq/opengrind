import java.util.HashMap;
import java.util.Map;

class Solution {
    public int fourSumCount(int[] nums1, int[] nums2, int[] nums3, int[] nums4) {
        // counts.get(s) is how many pairs of one number from nums1 and one from nums2 sum to s.
        Map<Integer, Integer> counts = new HashMap<>();
        for (int a : nums1) {
            for (int b : nums2) {
                int first = a + b;
                counts.merge(first, 1, Integer::sum);
            }
        }
        int tuples = 0;
        for (int c : nums3) {
            for (int d : nums4) {
                int second = c + d;
                int need = -second;  // the only first sum that brings the total to zero
                int found = counts.getOrDefault(need, 0);
                tuples += found;
            }
        }
        return tuples;
    }
}
