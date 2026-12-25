import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean kLengthApart(int[] nums, int k) {
        List<Integer> ones = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] == 1) {
                ones.add(i);
            }
        }
        for (int a = 0; a < ones.size(); a++) {
            for (int b = a + 1; b < ones.size(); b++) {
                int first = ones.get(a);
                int second = ones.get(b);
                // The gap: the boxes between these two 1s.
                int gap = second - first - 1;
                if (gap < k) {
                    return false;
                }
            }
        }
        return true;
    }
}
