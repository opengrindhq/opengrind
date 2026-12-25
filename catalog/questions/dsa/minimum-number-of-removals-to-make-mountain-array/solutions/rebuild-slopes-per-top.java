import java.util.Arrays;

class Solution {
    public int minimumMountainRemovals(int[] nums) {
        int n = nums.length;
        int[] reversedNums = new int[n];
        for (int i = 0; i < n; i++) reversedNums[i] = nums[n - 1 - i];
        int bestKept = 0;
        for (int top = 1; top < n - 1; top++) {
            int[] climbs = risingEndingAt(nums, top); // worked out again for every top
            int[] falls = risingEndingAt(reversedNums, n - 1 - top);
            int up = climbs[top];
            int down = falls[n - 1 - top];
            if (up >= 2 && down >= 2) bestKept = Math.max(bestKept, up + down - 1);
        }
        return n - bestKept;
    }

    // The longest strictly rising run ending at each position up to end, by comparing pairs.
    private int[] risingEndingAt(int[] seq, int end) {
        int[] lengths = new int[end + 1];
        Arrays.fill(lengths, 1);
        for (int i = 0; i <= end; i++) {
            for (int j = 0; j < i; j++) {
                if (seq[j] < seq[i]) lengths[i] = Math.max(lengths[i], lengths[j] + 1);
            }
        }
        return lengths;
    }
}
