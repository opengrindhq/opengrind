import java.math.BigInteger;

class Solution {
    public int superPow(int a, int[] b) {
        StringBuilder digits = new StringBuilder();
        for (int d : b) digits.append(d);
        BigInteger exponent = new BigInteger(digits.toString());
        long result = 1;
        for (BigInteger used = BigInteger.ZERO; used.compareTo(exponent) < 0; used = used.add(BigInteger.ONE)) {
            long product = result * a;
            result = product % 1337; // keep only what is left after the whole 1337s
        }
        return (int) result;
    }
}
