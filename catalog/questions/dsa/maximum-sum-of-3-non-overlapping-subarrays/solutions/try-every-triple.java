class Solution {
    public int[] maxSumOfThreeSubarrays(int[] nums, int k) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        int m = n - k + 1;
        long[] sums = new long[m];
        for (int i = 0; i < m; i++) {
            long windowSum = prefix[i + k] - prefix[i];
            sums[i] = windowSum;
        }

        int[] answer = new int[3];
        long bestTotal = -1;
        for (int a = 0; a < m - 2 * k; a++) {
            for (int b = a + k; b < m - k; b++) {
                for (int c = b + k; c < m; c++) {
                    long total = sums[a] + sums[b] + sums[c];
                    if (total > bestTotal) {
                        bestTotal = total;
                        answer = new int[] {a, b, c};
                    }
                }
            }
        }
        return answer;
    }
}
