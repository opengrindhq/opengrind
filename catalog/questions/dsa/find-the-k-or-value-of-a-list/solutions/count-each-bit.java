class Solution {
    public int findKOr(int[] nums, int k) {
        int result = 0;
        for (int bit = 0; bit < 31; bit++) {  // every number is below 2^31
            int count = 0;
            for (int x : nums) {
                count += (x >> bit) & 1;
            }
            if (count >= k) {
                result |= 1 << bit;
            }
        }
        return result;
    }
}
