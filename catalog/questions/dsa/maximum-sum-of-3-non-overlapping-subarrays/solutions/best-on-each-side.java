class Solution {
    public int[] maxSumOfThreeSubarrays(int[] nums, int k) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        int m = n - k + 1;
        long[] sums = new long[m];
        for (int s = 0; s < m; s++) {
            long before = prefix[s], through = prefix[s + k];
            long windowSum = through - before;
            sums[s] = windowSum;
        }

        int[] left = new int[m];
        int[] right = new int[m];
        int best = 0;
        for (int i = 0; i < m; i++) {
            if (sums[i] > sums[best]) best = i;
            left[i] = best;
        }
        best = m - 1;
        for (int j = m - 1; j >= 0; j--) {
            if (sums[j] >= sums[best]) best = j;
            right[j] = best;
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
