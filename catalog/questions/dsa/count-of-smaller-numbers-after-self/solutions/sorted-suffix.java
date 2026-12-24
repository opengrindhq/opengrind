import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] countSmaller(int[] nums) {
        List<Integer> ordered = new ArrayList<>();  // values to the right of the current position, kept sorted
        int[] counts = new int[nums.length];
        for (int i = nums.length - 1; i >= 0; i--) {
            int place = firstNotSmaller(ordered, nums[i]);
            counts[i] = place;
            ordered.add(place, nums[i]);
        }
        return counts;
    }

    // Binary search for the first place whose value is not smaller than the target.
    private int firstNotSmaller(List<Integer> ordered, int target) {
        int low = 0;
        int high = ordered.size();
        while (low < high) {
            int mid = (low + high) / 2;
            if (ordered.get(mid) < target) {
                low = mid + 1;
            } else {
                high = mid;
            }
        }
        return low;
    }
}
