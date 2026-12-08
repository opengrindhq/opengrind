class Solution {
    public int subarrayAndXor(int[] nums, int k) {
        int result = 0;
        for (int bit = 0; bit < 30; bit++) {
            long run = 0, total = 0;
            for (int x : nums) {
                if (((x >> bit) & 1) == 1) {
                    run++;
                    total += Math.min(run, k);
                } else {
                    run = 0;
                }
            }
            if (total % 2 == 1) result |= 1 << bit;
        }
        return result;
    }
}
