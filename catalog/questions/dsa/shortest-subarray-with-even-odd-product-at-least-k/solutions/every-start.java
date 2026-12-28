class Solution {
    public int shortestEvenOddProduct(int[] nums, int k) {
        int n = nums.length;
        int best = -1;
        for (int start = 0; start < n; start++) {
            long evens = 0;
            long odds = 0;
            for (int end = start; end < n; end++) {
                if (nums[end] % 2 == 0) {
                    evens++;
                } else {
                    odds++;
                }
                long score = evens * odds;
                if (score >= k) {
                    int length = end - start + 1;
                    if (best == -1 || length < best) {
                        best = length;
                    }
                    break;
                }
            }
        }
        return best;
    }
}
