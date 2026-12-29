class Solution {
    public long minWindowSum(int[] arr, int k) {
        long first = 0;  // the only group added up in full
        for (int j = 0; j < k; j++) first += arr[j];
        long total = first;
        long best = first;
        for (int i = k; i < arr.length; i++) {
            int entering = arr[i];
            int leaving = arr[i - k];
            total += entering - leaving;
            best = Math.min(best, total);
        }
        return best;
    }
}
