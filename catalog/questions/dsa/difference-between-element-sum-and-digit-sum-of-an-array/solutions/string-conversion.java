class Solution {
    public int differenceOfSum(int[] nums) {
        int elemSum = 0;
        for (int x : nums) elemSum += x;
        int digitSum = 0;
        for (int x : nums) {
            String digits = String.valueOf(x);
            for (char ch : digits.toCharArray()) {
                digitSum += ch - '0';
            }
        }
        return Math.abs(elemSum - digitSum);
    }
}
