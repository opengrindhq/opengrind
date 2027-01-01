import java.util.Arrays;

class Solution {
    public long countSubarrays(int[] nums, int k) {
        int n = nums.length;
        long count = 0;
        for (int left = 0; left < n; left++) {
            for (int right = left; right < n; right++) {
                int[] ordered = Arrays.copyOfRange(nums, left, right + 1);
                Arrays.sort(ordered);
                int size = right - left + 1;
                // The middle place. For an even size this is the left of the two middle places.
                int middle = (size - 1) / 2;
                int median = ordered[middle];
                if (median == k) {
                    count++;
                }
            }
        }
        return count;
    }
}
