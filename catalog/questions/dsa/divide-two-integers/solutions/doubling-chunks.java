class Solution {
    public int divide(int dividend, int divisor) {
        boolean negative = (dividend < 0) != (divisor < 0);
        long a = Math.abs((long) dividend);
        long b = Math.abs((long) divisor);
        // Doubled copies of the divisor that still fit, each with how many divisors it holds.
        List<long[]> chunks = new ArrayList<>();
        long value = b, count = 1;
        while (value <= a) {
            chunks.add(new long[] {value, count});
            value <<= 1;
            count <<= 1;
        }
        long quotient = 0;
        for (int i = chunks.size() - 1; i >= 0; i--) {
            if (a >= chunks.get(i)[0]) {
                a -= chunks.get(i)[0];
                quotient += chunks.get(i)[1];
            }
        }
        if (negative) quotient = -quotient;
        return (int) Math.max(Integer.MIN_VALUE, Math.min(Integer.MAX_VALUE, quotient));
    }
}
