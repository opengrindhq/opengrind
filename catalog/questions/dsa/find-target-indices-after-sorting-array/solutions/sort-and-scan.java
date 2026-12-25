import java.util.*;

class Solution {
    public int[] targetIndices(int[] nums, int target) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        List<Integer> positions = new ArrayList<>();
        for (int i = 0; i < ordered.length; i++) {
            int v = ordered[i];
            if (v == target) {
                positions.add(i);
            }
        }
        return positions.stream().mapToInt(Integer::intValue).toArray();
    }
}
