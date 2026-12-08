class Solution {
    public int[] rearrangeArray(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        // Positives fill the even slots in order, negatives fill the odd slots in order.
        int nextPositive = 0;
        int nextNegative = 1;
        for (int x : nums) {
            if (x > 0) {
                result[nextPositive] = x;
                nextPositive += 2;
            } else {
                result[nextNegative] = x;
                nextNegative += 2;
            }
        }
        return result;
    }
}
