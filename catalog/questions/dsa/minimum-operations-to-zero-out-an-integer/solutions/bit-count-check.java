class Solution {
    public int minOperationsToZero(int num1, int num2) {
        for (int count = 0; count <= 60; count++) {
            // What the powers of two must add up to.
            long rest = num1 - (long) count * num2;
            int ones = Long.bitCount(rest);
            if (ones <= count && count <= rest) return count;
        }
        return -1;
    }
}
