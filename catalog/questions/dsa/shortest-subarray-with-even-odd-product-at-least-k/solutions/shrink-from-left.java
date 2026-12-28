class Solution {
    public int shortestEvenOddProduct(int[] nums, int k) {
        int n = nums.length;
        int best = -1;
        long evens = 0;
        long odds = 0;
        int right = 0;
        long score = 0;
        for (int left = 0; left < n; left++) {
            while (right < n && score < k) {
                int value = nums[right];
                if (value % 2 == 0) {
                    evens++;
                } else {
                    odds++;
                }
                right++;
                score = evens * odds;
            }
            if (score < k) {
                break;
            }
            int length = right - left;
            if (best == -1 || length < best) {
                best = length;
            }
            int dropped = nums[left];
            if (dropped % 2 == 0) {
                evens--;
            } else {
                odds--;
            }
            score = evens * odds;
        }
        return best;
    }
}
