class Solution {
    public int divide(int dividend, int divisor) {
        boolean negative = (dividend < 0) != (divisor < 0);
        long a = Math.abs((long) dividend);
        long b = Math.abs((long) divisor);
        long quotient = 0;
        while (a >= b) {
            a -= b;
            quotient += 1;
        }
        long answer = negative ? -quotient : quotient;
        return (int) Math.max(Integer.MIN_VALUE, Math.min(Integer.MAX_VALUE, answer));
    }
}
