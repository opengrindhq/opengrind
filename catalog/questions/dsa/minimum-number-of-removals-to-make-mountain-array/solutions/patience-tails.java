class Solution {
    public int minimumMountainRemovals(int[] nums) {
        int n = nums.length;
        int[] up = risingEndingAt(nums);
        int[] down = reversed(risingEndingAt(reversed(nums))); // read backwards, a fall is a climb
        int bestKept = 0;
        for (int top = 1; top < n - 1; top++) {
            if (up[top] >= 2 && down[top] >= 2) bestKept = Math.max(bestKept, up[top] + down[top] - 1);
        }
        return n - bestKept;
    }

    // tails[k] is the smallest value that ends a strictly rising run of length k + 1 so far.
    private int[] risingEndingAt(int[] seq) {
        int[] tails = new int[seq.length];
        int size = 0; // how many tails are kept
        int[] lengths = new int[seq.length];
        for (int k = 0; k < seq.length; k++) {
            int x = seq[k];
            // Binary search for the first tail that isn't smaller than x.
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (tails[mid] < x) lo = mid + 1;
                else hi = mid;
            }
            tails[lo] = x;
            if (lo == size) size++;
            lengths[k] = lo + 1;
        }
        return lengths;
    }

    private int[] reversed(int[] values) {
        int n = values.length;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) result[i] = values[n - 1 - i];
        return result;
    }
}
