import java.util.*;

class Solution {
    public int medianOfUniquenessArray(int[] nums) {
        int n = nums.length;
        int size = 1;
        Set<Integer> kinds = new HashSet<>();
        for (int x : nums) {
            size = Math.max(size, x + 1);
            kinds.add(x);
        }
        long subarrays = (long) n * (n + 1) / 2;
        // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
        long place = (subarrays - 1) / 2 + 1;

        int low = 1, high = kinds.size();
        while (low < high) {
            int mid = (low + high) / 2;
            // Count the subarrays with at most mid different values.
            int[] seen = new int[size];
            int distinct = 0, left = 0;
            long count = 0;
            for (int right = 0; right < n; right++) {
                int x = nums[right];
                if (seen[x] == 0) distinct++;
                seen[x]++;
                while (distinct > mid) {
                    int gone = nums[left];
                    seen[gone]--;
                    if (seen[gone] == 0) distinct--;
                    left++;
                }
                int width = right - left + 1;
                count += width;
            }
            if (count >= place) high = mid;
            else low = mid + 1;
        }
        return low;
    }
}
