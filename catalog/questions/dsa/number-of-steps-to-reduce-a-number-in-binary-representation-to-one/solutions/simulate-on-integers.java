import java.math.BigInteger;

class Solution {
    public int numSteps(String s) {
        BigInteger x = new BigInteger(s, 2);
        int steps = 0;
        while (!x.equals(BigInteger.ONE)) {
            if (!x.testBit(0)) {
                x = x.shiftRight(1);
            } else {
                x = x.add(BigInteger.ONE);
            }
            steps += 1;
        }
        return steps;
    }
}
