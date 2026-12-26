import java.util.HashMap;
import java.util.Map;

class Solution {
    public int minimumIndex(int[] nums) {
        int n = nums.length;
        // Only one value can dominate both parts: the one that dominates the whole list. So find it first.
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
            int leftSize = i + 1;
            int rightSize = n - leftSize;
            boolean leftOk = 2 * left > leftSize;
            boolean rightOk = 2 * right > rightSize;
            if (leftOk && rightOk) return i;
        }
        return -1;
    }
}
