class Solution {
    public long maxSum(int[] arr1, int[] arr2) {
        return bestFrom(arr1, arr2, new int[arr1.length], 0);
    }

    // Best score once indices 0 to i - 1 are decided.
    private long bestFrom(int[] arr1, int[] arr2, int[] swapped, int i) {
        int n = arr1.length;
        if (i == n) {
            int[] top = new int[n];
            int[] bottom = new int[n];
            long gaps = 0;  // inside each index
            long links = 0;  // from each index to the next
            for (int k = 0; k < n; k++) {
                top[k] = swapped[k] == 1 ? arr2[k] : arr1[k];
                bottom[k] = swapped[k] == 1 ? arr1[k] : arr2[k];
                gaps += Math.abs(top[k] - bottom[k]);
                if (k > 0) {
                    links += Math.abs(top[k] - bottom[k - 1]);
                }
            }
            long score = gaps + links;
            return score;
        }
        swapped[i] = 0;
        long ifKept = bestFrom(arr1, arr2, swapped, i + 1);
        swapped[i] = 1;
        long ifSwapped = bestFrom(arr1, arr2, swapped, i + 1);
        return Math.max(ifKept, ifSwapped);
    }
}
