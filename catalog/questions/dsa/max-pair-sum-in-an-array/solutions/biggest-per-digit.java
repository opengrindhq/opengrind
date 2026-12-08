class Solution {
    public int maxSum(int[] nums) {
        int[] biggest = new int[10];  // biggest number seen so far for each largest digit; 0 means none yet
        int best = -1;
        for (int x : nums) {
            int digit = 0;
            for (int rest = x; rest > 0; rest /= 10) {
                digit = Math.max(digit, rest % 10);
            }
            if (biggest[digit] > 0) {
                best = Math.max(best, biggest[digit] + x);
            }
            biggest[digit] = Math.max(biggest[digit], x);
        }
        return best;
    }
}
