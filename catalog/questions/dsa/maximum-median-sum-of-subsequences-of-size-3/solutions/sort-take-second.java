import java.util.Arrays;

class Solution {
    public long maxMedianSum(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        long total = 0;
        for (int i = 0; i < n / 3; i++) {
            int mid = n - 2 - 2 * i; // its larger neighbour, at mid + 1, is the partner above it
            int median = ordered[mid];
            total += median;
        }
        return total;
    }
}
