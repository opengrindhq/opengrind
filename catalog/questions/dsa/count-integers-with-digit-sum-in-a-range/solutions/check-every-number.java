import java.math.BigInteger;

class Solution {
    private static final int MOD = 1_000_000_007;

    public int countGoodIntegers(String num1, String num2, int minSum, int maxSum) {
        // A bound can pass the 64-bit limit, so the numbers are BigIntegers.
        BigInteger high = new BigInteger(num2);
        int count = 0;
        for (BigInteger number = new BigInteger(num1); number.compareTo(high) <= 0; number = number.add(BigInteger.ONE)) {
            int digitSum = 0;
            for (char c : number.toString().toCharArray()) digitSum += c - '0';
            if (digitSum >= minSum && digitSum <= maxSum) count = (count + 1) % MOD;
        }
        return count;
    }
}
