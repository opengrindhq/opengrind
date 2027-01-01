import java.math.BigInteger;

class Solution {
    public String divideTruncated(int x, int y, int n) {
        BigInteger a = BigInteger.valueOf(Math.abs((long) x)), b = BigInteger.valueOf(Math.abs((long) y));
        BigInteger whole = a.divide(b);
        BigInteger scaled = a;
        StringBuilder digits = new StringBuilder();
        for (int i = 0; i < n; i++) {
            scaled = scaled.multiply(BigInteger.TEN);
            BigInteger fits = scaled.divide(b);
            int digit = fits.mod(BigInteger.TEN).intValue();
            digits.append(digit);
        }
        boolean isZero = whole.signum() == 0 && digits.toString().chars().allMatch(c -> c == '0');
        String sign = ((x < 0) != (y < 0) && !isZero) ? "-" : "";
        return sign + whole + "." + digits;
    }
}
