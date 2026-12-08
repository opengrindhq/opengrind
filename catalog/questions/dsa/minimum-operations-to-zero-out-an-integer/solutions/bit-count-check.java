class Solution {
    public int minOperationsToZero(int num1, int num2) {
        for (int count = 0; count <= 60; count++) {
            long rest = (long) num1 - (long) count * num2;
            if (rest >= count && Long.bitCount(rest) <= count) return count;
        }
        return -1;
    }
}
