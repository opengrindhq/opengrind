class Solution {
    public int minElement(int[] nums) {
        int best = Integer.MAX_VALUE;
        for (int n : nums) {
            int total = 0;
            for (; n > 0; n /= 10) total += n % 10;
            best = Math.min(best, total);
        }
        return best;
    }
}
