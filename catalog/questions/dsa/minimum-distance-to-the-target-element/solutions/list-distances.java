import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int getMinDistance(int[] nums, int target, int start) {
        List<Integer> distances = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] == target) {
                int distance = Math.abs(i - start);
                distances.add(distance);
            }
        }
        int best = Collections.min(distances);
        return best;
    }
}
