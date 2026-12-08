class Solution {
    public int countDigitOne(int n) {
        long total = 0;
        for (long place = 1; place <= n; place *= 10) {
            long high = n / (place * 10);  // the digits above this column
            long digit = (n / place) % 10;  // the digit in this column
            long low = n % place;  // the digits below this column
            total += high * place;
            if (digit > 1) {
                total += place;
            } else if (digit == 1) {
                total += low + 1;
            }
        }
        return (int) total;
    }
}
