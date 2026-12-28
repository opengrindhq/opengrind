import java.util.*;

class Solution {
    public int minimumDeletions(int[] nums) {
        int n = nums.length;
        int low = nums[0];
        int high = nums[0];
        for (int value : nums) {
            low = Math.min(low, value);
            high = Math.max(high, value);
        }
        int best = n;
        for (int front = 0; front <= n; front++) {
            List<Integer> works = new ArrayList<>(); // with this front cut, the back cuts that clear both values
            for (int back = 0; back <= n - front; back++) {
                List<Integer> removed = new ArrayList<>();
                for (int i = 0; i < front; i++) removed.add(nums[i]);
                for (int i = n - back; i < n; i++) removed.add(nums[i]);
                if (removed.contains(low) && removed.contains(high)) {
                    works.add(back);
                    best = Math.min(best, front + back);
                }
            }
        }
        return best;
    }
}
