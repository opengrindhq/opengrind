class Solution {
    public long minWindowSum(int[] arr, int k) {
        long best = Long.MAX_VALUE;
        for (int start = 0; start + k <= arr.length; start++) {
            long total = 0;  // every value of this group, from scratch
            for (int j = start; j < start + k; j++) total += arr[j];
            best = Math.min(best, total);
        }
        return best;
    }
}
