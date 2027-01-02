import java.math.BigInteger;

class Solution {
    public int[] divisibilityArray(String word, int m) {
        int[] result = new int[word.length()];
        BigInteger divisor = BigInteger.valueOf(m);
        BigInteger value = BigInteger.ZERO;
        for (int i = 0; i < word.length(); i++) {
            int digit = word.charAt(i) - '0';
            value = value.multiply(BigInteger.TEN).add(BigInteger.valueOf(digit));
            BigInteger remainder = value.mod(divisor);
            result[i] = remainder.signum() == 0 ? 1 : 0;
        }
        return result;
    }
}
