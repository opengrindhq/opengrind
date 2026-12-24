class Solution {
    public int maximumSum(int[] arr) {
        // A value far below any possible sum, so adding a value to it never looks like a real total.
        long none = -1000000000000000000L;
        long keep = arr[0];  // best sum of a part ending here, with nothing deleted
        long skip = none;    // best sum of a part ending here, with one element deleted
        long best = arr[0];
        for (int i = 1; i < arr.length; i++) {
            long x = arr[i];
            long longerSkip = skip + x;  // the deletion came earlier, so x joins that part
            long longerKeep = keep + x;  // nothing is deleted, and x joins that part
            // Deleting x leaves the best part that ended just before it.
            skip = Math.max(longerSkip, keep);
            keep = Math.max(longerKeep, x);
            best = Math.max(best, Math.max(keep, skip));
        }
        return (int) best;
    }
}
