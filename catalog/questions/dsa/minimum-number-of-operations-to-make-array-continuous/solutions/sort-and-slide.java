class Solution {
    public int minOperations(int[] nums) {
        int n = nums.length;
        int[] values = Arrays.stream(nums).distinct().sorted().toArray();
        int best = 0, right = 0;
        for (int left = 0; left < values.length; left++) {
            // Stretch the run to the right while its span still fits in n values.
            while (right < values.length && values[right] - values[left] <= n - 1) right++;
            best = Math.max(best, right - left);
        }
        return n - best;
    }
}
