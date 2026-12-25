class Solution {
    public int countRegistrations(int districts, int letters, int[] digits) {
        long k = digits.length;
        // What one district can issue, whatever its code is.
        long series = letters * letters;
        long numbers = 1;
        for (int place = 0; place < 4; place++) {
            numbers *= k;
        }
        long share = series * numbers;
        // Only k * k two-digit codes exist, and no two districts share one.
        long pool = k * k;
        long codes = Math.min((long) districts, pool);
        long total = codes * share;
        return (int) total;
    }
}
