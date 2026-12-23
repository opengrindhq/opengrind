import java.util.ArrayList;
import java.util.List;

class Solution {
    public int splitArray(int[] nums, int k) {
        // The largest number has to sit in some part, so no smaller cap can hold.
        int largest = 0;
        for (int x : nums) {
            largest = Math.max(largest, x);
        }
        for (int cap = largest;; cap++) {
            List<List<Integer>> parts = fill(nums, cap);
            int needed = parts.size();
            if (needed <= k) {
                return cap;
            }
        }
    }

    // Keep adding to the open part. Start a new one only when the next number would push it over the cap.
    private List<List<Integer>> fill(int[] nums, int cap) {
        List<List<Integer>> parts = new ArrayList<>();
        parts.add(new ArrayList<>());
        long current = 0;
        for (int x : nums) {
            long grown = current + x;
            if (grown > cap) {
                parts.add(new ArrayList<>());
                current = x;
            } else {
                current = grown;
            }
            parts.get(parts.size() - 1).add(x);
        }
        return parts;
    }
}
