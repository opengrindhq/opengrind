class Solution {
    public int minimumMountainRemovals(int[] nums) {
        int n = nums.length;
        int[] up = risingEndingAt(nums);
        int[] reversed = new int[n];
        for (int i = 0; i < n; i++) reversed[i] = nums[n - 1 - i];
        int[] fromRight = risingEndingAt(reversed);
        int bestKept = 0;
        for (int top = 1; top < n - 1; top++) {
            int down = fromRight[n - 1 - top];
            if (up[top] >= 2 && down >= 2) bestKept = Math.max(bestKept, up[top] + down - 1);
        }
        return n - bestKept;
    }

    // tails[k] is the smallest value that ends a strictly rising run of length k + 1 so far.
    private int[] risingEndingAt(int[] seq) {
        int[] tails = new int[seq.length];
        int size = 0;
        int[] lengths = new int[seq.length];
        for (int k = 0; k < seq.length; k++) {
            int x = seq[k];
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (tails[mid] < x) lo = mid + 1;
                else hi = mid;
            }
            tails[lo] = x;
            if (lo == size) size++;
            lengths[k] = lo + 1;
        }
        return lengths;
    }
}
