class Solution {
    public int minElement(int[] nums) {
        int best = Integer.MAX_VALUE;
        for (int x : nums) {
            int total = 0;
            int rest = x;
            while (rest > 0) {
                int digit = rest % 10;
                total += digit;
                rest /= 10;
            }
            best = Math.min(best, total);
        }
        return best;
    }
}
