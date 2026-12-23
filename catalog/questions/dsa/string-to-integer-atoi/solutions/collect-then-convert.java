import java.math.BigInteger;

class Solution {
    public int myAtoi(String s) {
        int i = 0, n = s.length();
        while (i < n && s.charAt(i) == ' ') i++;
        int sign = 1;
        StringBuilder digits = new StringBuilder();
        if (i < n && (s.charAt(i) == '+' || s.charAt(i) == '-')) {
            sign = s.charAt(i) == '-' ? -1 : 1;
            i++;
        }
        while (i < n && s.charAt(i) >= '0' && s.charAt(i) <= '9') {
            digits.append(s.charAt(i));
            i++;
        }
        if (digits.length() == 0) return 0;
        // 200 digits don't fit in a long.
        BigInteger number = new BigInteger(digits.toString());
        BigInteger answer = number.multiply(BigInteger.valueOf(sign))
            .min(BigInteger.valueOf(Integer.MAX_VALUE))
            .max(BigInteger.valueOf(Integer.MIN_VALUE));
        return answer.intValue();
    }
}
