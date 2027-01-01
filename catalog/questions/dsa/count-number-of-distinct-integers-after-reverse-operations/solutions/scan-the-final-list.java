class Solution {
    public int countDistinctIntegers(int[] nums) {
        int n = nums.length;
        int[] full = new int[2 * n];
        for (int k = 0; k < n; k++) {
            full[k] = nums[k];
            int rest = nums[k];
            int reversedX = 0;
            while (rest > 0) {
                int digit = rest % 10;
                int shifted = reversedX * 10; // make room for one more digit
                reversedX = shifted + digit;
                rest /= 10;
            }
            full[n + k] = reversedX;
        }

        int count = 0;
        for (int i = 0; i < full.length; i++) {
            // Look for an equal value before position i. Only the first copy of a value is counted.
            int j = 0;
            while (j < i && full[j] != full[i]) j++;
            if (j == i) count++;
        }
        return count;
    }
}
