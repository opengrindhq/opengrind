import java.util.Arrays;

class Solution {
    public long subArrayRanges(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                int[] piece = Arrays.copyOfRange(nums, start, end + 1);
                int low = piece[0], high = piece[0];
                for (int value : piece) {
                    low = Math.min(low, value);
                    high = Math.max(high, value);
                }
                long gap = (long) high - low;
                total += gap;
            }
        }
        return total;
    }
}
