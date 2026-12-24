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

        int[] left = new int[m];
        int[] right = new int[m];
        int best = 0;
        for (int i = 0; i < m; i++) {
            if (sums[i] > sums[best]) best = i;
            left[i] = best;
        }
        best = m - 1;
        for (int i = m - 1; i >= 0; i--) {
            if (sums[i] >= sums[best]) best = i;
            right[i] = best;
        }

        int[] answer = new int[3];
        long bestTotal = -1;
        for (int b = k; b < m - k; b++) {
            int a = left[b - k], c = right[b + k];
            long total = sums[a] + sums[b] + sums[c];
            if (total > bestTotal) {
                bestTotal = total;
                answer = new int[] {a, b, c};
            }
        }
        return answer;
    }
}
