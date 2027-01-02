class Solution {
    public long maxWeightedSum(int[] arr) {
        long total = 0;
        for (int i = 0; i < arr.length; i++) total += (long) arr[i] * (i + 1);
        return total + bestFrom(arr, 0);
    }

    // The largest gain from swaps among the values from index i on.
    private long bestFrom(int[] arr, int i) {
        if (i >= arr.length - 1) {
            return 0;  // one value or none: no pair to swap
        }
        long rest = bestFrom(arr, i + 2);  // swapping i and i + 1 uses both
        long change = (long) arr[i] - arr[i + 1];
        long swap = rest + change;
        long leave = bestFrom(arr, i + 1);
        long best = Math.max(leave, swap);
        return best;
    }
}
