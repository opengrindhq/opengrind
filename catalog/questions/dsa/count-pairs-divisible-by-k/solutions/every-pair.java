class Solution {
    public long countPairs(int[] arr, int k) {
        long total = 0;
        int n = arr.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long pairSum = (long) arr[i] + arr[j];
                long over = pairSum % k; // how far the sum is past a multiple of k
                if (over == 0) {
                    total++;
                }
            }
        }
        return total;
    }
}
