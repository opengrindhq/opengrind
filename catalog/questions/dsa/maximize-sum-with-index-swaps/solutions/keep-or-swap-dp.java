class Solution {
    public long maxSum(int[] arr1, int[] arr2) {
        // best[c]: the best score so far when the last index is kept (c = 0) or swapped (c = 1).
        int n = arr1.length;
        long first = Math.abs(arr1[0] - arr2[0]);
        long[] best = {first, first};
        for (int i = 1; i < n; i++) {
            long kept = best[0];
            long swapped = best[1];
            int bottomKept = arr2[i - 1];
            int bottomSwapped = arr1[i - 1];
            long gap = Math.abs(arr1[i] - arr2[i]);
            long[] nextBest = new long[2];
            for (int choice = 0; choice < 2; choice++) {
                int top = choice == 0 ? arr1[i] : arr2[i];
                long linkKept = Math.abs(top - bottomKept);
                long linkSwapped = Math.abs(top - bottomSwapped);
                long fromKept = kept + linkKept;
                long fromSwapped = swapped + linkSwapped;
                long total = Math.max(fromKept, fromSwapped) + gap;
                nextBest[choice] = total;
            }
            best = nextBest;
        }
        long result = Math.max(best[0], best[1]);
        return result;
    }
}
