class Solution {
    public int maxResult(int[] nums, int k) {
        int n = nums.length;
        int[] best = new int[n]; // best[i]: the largest score of a walk that lands on i
        best[0] = nums[0];
        for (int i = 1; i < n; i++) {
            int start = Math.max(0, i - k); // the furthest position that can jump to i
            int source = start; // the position to jump from: the best score in reach
            for (int j = start; j < i; j++) {
                if (best[j] > best[source]) source = j;
            }
            best[i] = nums[i] + best[source];
        }
        return best[n - 1];
    }
}
