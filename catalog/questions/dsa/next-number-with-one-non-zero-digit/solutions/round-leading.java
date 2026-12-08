class Solution {
    public long nextOneDigitNumber(long n) {
        long p = 1;
        while (p <= n / 10) p *= 10;
        return (n / p + 1) * p;
    }
}
