class Solution {
    public int differenceOfSum(int[] nums) {
        int elemSum = 0;
        int digitSum = 0;
        for (int x : nums) {
            elemSum += x;
            int val = x;
            while (val > 0) {
                int digit = val % 10;
                digitSum += digit;
                val /= 10;
            }
        }
        return Math.abs(elemSum - digitSum);
    }
}
