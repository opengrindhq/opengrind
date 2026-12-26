import java.util.Arrays;

class Solution {
    public int longestSharedDigits(int[] nums) {
        int n = nums.length;
        // Each set of digits is one integer: bit d is on when the number contains the digit d.
        int[] digitSets = new int[n];
        for (int i = 0; i < n; i++) {
            for (int rest = nums[i]; rest > 0; rest /= 10) {
                digitSets[i] |= 1 << (rest % 10);
            }
        }
        // best[i]: the longest chain that ends at nums[i]. Alone, a number is a chain of 1.
        int[] best = new int[n];
        Arrays.fill(best, 1);
        int answer = 1;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                int shared = digitSets[i] & digitSets[j];
                if (shared != 0 && best[j] + 1 > best[i]) {
                    best[i] = best[j] + 1;
                }
            }
            answer = Math.max(answer, best[i]);
        }
        return answer;
    }
}
