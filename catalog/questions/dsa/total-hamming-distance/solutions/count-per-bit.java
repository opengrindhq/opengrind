class Solution {
    public int totalHammingDistance(int[] nums) {
        int n = nums.length;
        int total = 0;
        for (int bit = 0; bit < 30; bit++) {
            int ones = 0;
            for (int x : nums) {
                ones += (x >> bit) & 1;
            }
            int zeros = n - ones;
            // A pair differs in this column when one number has a 1 there and the other has a 0.
            int differ = ones * zeros;
            total += differ;
        }
        return total;
    }
}
