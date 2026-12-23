import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] rearrangeArray(int[] nums) {
        List<Integer> positives = new ArrayList<>();
        List<Integer> negatives = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] > 0) {
                positives.add(nums[i]);
            } else {
                negatives.add(nums[i]);
            }
        }
        // The counts are equal, so both lists run out together, and the positive always comes first.
        int[] result = new int[nums.length];
        for (int k = 0; k < positives.size(); k++) {
            result[2 * k] = positives.get(k);
            result[2 * k + 1] = negatives.get(k);
        }
        return result;
    }
}
