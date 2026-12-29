import java.util.*;

class Solution {
    public int medianOfUniquenessArray(int[] nums) {
        int n = nums.length;
        List<Integer> counts = new ArrayList<>();
        for (int start = 0; start < n; start++) {
            Set<Integer> seen = new HashSet<>();
            for (int end = start; end < n; end++) {
                seen.add(nums[end]);
                counts.add(seen.size());
            }
        }
        List<Integer> ordered = new ArrayList<>(counts);
        Collections.sort(ordered);
        // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
        int place = (ordered.size() - 1) / 2 + 1;
        return ordered.get(place - 1);
    }
}
