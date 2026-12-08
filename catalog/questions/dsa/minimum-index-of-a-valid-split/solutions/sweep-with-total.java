import java.util.HashMap;
import java.util.Map;

class Solution {
    public int minimumIndex(int[] nums) {
        int n = nums.length;
        // Only one value can dominate both halves, and it must dominate the whole list, so find that value first.
        Map<Integer, Integer> total = new HashMap<>();
        for (int v : nums) total.merge(v, 1, Integer::sum);
        int x = nums[0], countX = 0;
        for (Map.Entry<Integer, Integer> e : total.entrySet()) {
            if (e.getValue() > countX) {
                x = e.getKey();
                countX = e.getValue();
            }
        }
        int left = 0;
        for (int i = 0; i < n - 1; i++) {
            if (nums[i] == x) left++;
            int right = countX - left;
            if (2 * left > i + 1 && 2 * right > n - 1 - i) return i;
        }
        return -1;
    }
}
