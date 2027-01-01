import java.util.HashSet;
import java.util.Set;

class Solution {
    public int[] distinctDifferenceArray(int[] nums) {
        int n = nums.length;
        int[] diff = new int[n];
        for (int i = 0; i < n; i++) {
            // The left part is nums[0..i]; the right part is everything after index i.
            Set<Integer> prefix = new HashSet<>();
            Set<Integer> tail = new HashSet<>();
            for (int j = 0; j <= i; j++) prefix.add(nums[j]);
            for (int j = i + 1; j < n; j++) tail.add(nums[j]);
            int left = prefix.size();
            int right = tail.size();
            int entry = left - right;
            diff[i] = entry;
        }
        return diff;
    }
}
