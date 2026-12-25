class Solution {
    public int[] maxSubsequence(int[] nums, int k) {
        int n = nums.length;
        int[] best = null;
        long best_sum = 0;
        // Every way to choose k positions, each written from left to right, starting with the first k.
        int[] pick = new int[k];
        for (int i = 0; i < k; i++) pick[i] = i;
        while (true) {
            long total = 0;
            for (int i : pick) total += nums[i];
            if (best == null || total > best_sum) {
                best_sum = total;
                best = pick.clone();
            }
            // The next choice: raise the last position that still can go up, and restart the ones after it.
            int j = k - 1;
            while (j >= 0 && pick[j] == n - k + j) j--;
            if (j < 0) break;
            pick[j]++;
            for (int m = j + 1; m < k; m++) pick[m] = pick[m - 1] + 1;
        }
        int[] answer = new int[k];
        for (int i = 0; i < k; i++) answer[i] = nums[best[i]];
        return answer;
    }
}
