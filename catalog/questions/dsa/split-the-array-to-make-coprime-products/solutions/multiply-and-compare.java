import java.math.BigInteger;

class Solution {
    public int findValidSplit(int[] nums) {
        // The products are far too big for a long, so every one of them is a BigInteger.
        BigInteger total = BigInteger.ONE;
        for (int x : nums) total = total.multiply(BigInteger.valueOf(x));
        BigInteger left = BigInteger.ONE;
        for (int i = 0; i < nums.length - 1; i++) {
            left = left.multiply(BigInteger.valueOf(nums[i]));
            BigInteger right = total.divide(left);
            BigInteger shared = left.gcd(right);
            if (shared.equals(BigInteger.ONE)) return i;
        }
        return -1;
    }
}
