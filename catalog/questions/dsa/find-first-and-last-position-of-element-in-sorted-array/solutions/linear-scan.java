import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] searchRange(int[] nums, int target) {
        List<Integer> positions = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (value == target) {
                positions.add(i);
            }
        }
        if (positions.isEmpty()) {
            return new int[]{-1, -1};
        }
        return new int[]{positions.get(0), positions.get(positions.size() - 1)};
    }
}
