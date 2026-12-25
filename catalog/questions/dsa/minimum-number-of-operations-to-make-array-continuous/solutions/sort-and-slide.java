class Solution {
    public int minOperations(int[] nums) {
        int n = nums.length;
        int[] values = Arrays.stream(nums).distinct().sorted().toArray();
        int best = 0, right = 0;
        for (int left = 0; left < values.length; left++) {
            int low = values[left];
            int high = low + n - 1;  // n numbers in a row, counting low itself
            // A later start reaches at least as far, so right carries on from where it was.
            while (right < values.length && values[right] <= high) right++;
            int kept = right - left;
            best = Math.max(best, kept);
        }
        return n - best;
    }
}
