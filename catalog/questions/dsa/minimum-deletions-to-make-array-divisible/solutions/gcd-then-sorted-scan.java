class Solution {
    public int minOperations(int[] nums, int[] numsDivide) {
        // A value divides every number in numsDivide exactly when it divides their greatest common divisor.
        int divisor = 0;
        for (int target : numsDivide) divisor = gcd(divisor, target);
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int deleted = 0;
        for (int value : ordered) {
            int left = divisor % value;
            if (left == 0) return deleted;
            deleted++;
        }
        return -1;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }
}
