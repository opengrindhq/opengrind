import java.math.BigInteger;

class Solution {
    public int[] plusOne(int[] digits) {
        StringBuilder text = new StringBuilder();
        for (int digit : digits) {
            text.append(digit);
        }
        BigInteger number = new BigInteger(text.toString()).add(BigInteger.ONE);
        return number.toString().chars().map(c -> c - '0').toArray();
    }
}
