import java.math.BigInteger;

class Solution {
    public int arraySign(int[] nums) {
        BigInteger product = BigInteger.ONE;
        for (int x : nums) {
            product = product.multiply(BigInteger.valueOf(x));
        }
        return product.signum();
    }
}
