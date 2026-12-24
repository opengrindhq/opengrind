import java.util.Arrays;
import java.util.HashSet;
import java.util.Set;

class Solution {
    private int target;
    private int[] buckets;

    public boolean canPartitionKSubsets(int[] nums, int k) {
        int total = 0;
        for (int x : nums) total += x;
        if (total % k != 0) return false;
        target = total / k;
        // Sort, then turn the order round: largest first.
        Arrays.sort(nums);
        for (int a = 0, b = nums.length - 1; a < b; a++, b--) {
            int held = nums[a];
            nums[a] = nums[b];
            nums[b] = held;
        }
        if (nums[0] > target) return false;
        buckets = new int[k];
        return place(nums, 0);
    }

    private boolean place(int[] nums, int i) {
        if (i == nums.length) return true;
        int x = nums[i];
        Set<Integer> tried = new HashSet<>();
        for (int j = 0; j < buckets.length; j++) {
            // Buckets with the same sum are interchangeable: try one of each.
            if (buckets[j] + x <= target && !tried.contains(buckets[j])) {
                tried.add(buckets[j]);
                buckets[j] += x;
                if (place(nums, i + 1)) return true;
                buckets[j] -= x;
            }
        }
        return false;
    }
}
