class Solution {
    public int minOperations(int[] nums, int[] numsDivide) {
        // A value divides every number in numsDivide exactly when it divides their greatest common divisor.
        int divisor = 0;
        for (int value : numsDivide) {
            int a = divisor, b = value;
            while (b != 0) {
                int t = a % b;
                a = b;
                b = t;
            }
            divisor = a;
        }
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        int deleted = 0;
        for (int value : sorted) {
            if (divisor % value == 0) return deleted;
            deleted++;
        }
        return -1;
    }
}
