import java.util.Arrays;

class Solution {
    public int sumImbalanceNumbers(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                int[] ordered = Arrays.copyOfRange(nums, start, end + 1);
                Arrays.sort(ordered);
                int gaps = 0;
                for (int i = 1; i < ordered.length; i++) {
                    int jump = ordered[i] - ordered[i - 1];
                    if (jump > 1) gaps++;
                }
                total += gaps;
            }
        }
        return (int) total;
    }
}
