class Solution {
    public boolean isSameAfterReversals(int num) {
        long first = 0;
        for (long x = num; x > 0; x /= 10) {
            first = first * 10 + x % 10;
        }
        long second = 0;
        for (long x = first; x > 0; x /= 10) {
            second = second * 10 + x % 10;
        }
        return second == num;
    }
}
