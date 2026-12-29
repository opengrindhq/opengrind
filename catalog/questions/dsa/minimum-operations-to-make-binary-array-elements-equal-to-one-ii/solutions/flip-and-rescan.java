class Solution {
    public int minOperations(int[] nums) {
        // Rewrites the array for real each time a zero is met, then keeps scanning.
        int[] values = nums.clone();
        int ops = 0;
        for (int i = 0; i < values.length; i++) {
            if (values[i] == 0) {
                ops++;
                for (int j = i; j < values.length; j++) {
                    values[j] ^= 1;
                }
            }
        }
        return ops;
    }
}
