import java.math.BigInteger;

class Solution {
    public String smallestStable(String digits, int k) {
        int n = digits.length();
        // The answer can't start with 0, so the smallest prefix is a 1 followed by zeros.
        BigInteger prefix = BigInteger.TEN.pow(k - 1);
        while (true) {
            String repeated = prefix.toString().repeat(n / k + 1).substring(0, n);
            if (repeated.compareTo(digits) >= 0) return repeated;
            prefix = prefix.add(BigInteger.ONE);
        }
    }
}
