import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int findKthLargest(int[] nums, int k) {
        List<Integer> ordered = new ArrayList<>();
        for (int value : nums) ordered.add(value);
        ordered.sort(Collections.reverseOrder());
        return ordered.get(k - 1);
    }
}
