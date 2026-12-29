import java.math.BigInteger;

class Solution {
    public int minOperations(String s) {
        BigInteger x = new BigInteger(s, 2);
        int steps = 0;
        while (x.signum() != 0) {
            boolean odd = x.testBit(0);  // the last digit
            if (odd) {
                x = x.subtract(BigInteger.ONE);
            } else {
                x = x.shiftRight(1);
            }
            steps++;
        }
        return steps;
    }
}
